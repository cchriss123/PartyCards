using System.Net;
using System.Net.Sockets;
using PartyCards.Models;
using PartyCards.Networking;
using PartyCards.Networking.Protocol;
using PartyCards.PlayerControllers;
using PartyCards.PlayerInteractions;
using PartyCards.Startup;

namespace PartyCards.Tests.Interactions;

public class PlayerInteractionTests
{
    [Fact]
    public async Task BotIgnoresFeedbackAndStillChoosesTheFirstCard()
    {
        var bot = Assert.Single(GameLobby.CreateBots(1));
        var interaction = bot.Controller;
        var green = new Card("Dangerous", CardType.Green);

        await interaction.NotifyAsync(new GameNotification("New round", [green]));
        await interaction.SetStatusAsync("Waiting for players...");

        var request = new SelectionRequest("Choose a card",
            [new Card("Fire", CardType.Red), new Card("Ice", CardType.Red)], [green]);

        var indices = await interaction.SelectIndexesAsync(request);
        Assert.Equal(0, Assert.Single(indices));
        await interaction.ShowGameResultAsync(new GameResult(1, []));
    }

    [Fact]
    public async Task NetworkInteractionSendsEachFeedbackTypeInOrder()
    {
        using var server = new GameServer(port: 0);
        server.Start();

        var timeout = TimeSpan.FromSeconds(5);
        using var client = new TcpClient();
        await client.ConnectAsync(IPAddress.Loopback, server.Port).WaitAsync(timeout);
        using var reader = new NetworkConnection(client);

        var connection = await server.AcceptConnectionAsync().WaitAsync(timeout);
        IPlayerController controller = new NetworkPlayerController(connection);

        await controller.SetStatusAsync("Waiting for the judge...");
        await controller.NotifyAsync(new GameNotification("Round over", []));
        await controller.ShowGameResultAsync(new GameResult(3, []));

        var status = await reader.ReceiveAsync<NetworkMessage>().WaitAsync(timeout);
        Assert.Equal(MessageType.Status, status.Type);
        Assert.Equal("Waiting for the judge...", status.GetPayload<string>());

        var notification = await reader.ReceiveAsync<NetworkMessage>().WaitAsync(timeout);
        Assert.Equal(MessageType.GameNotification, notification.Type);
        Assert.Equal("Round over", notification.GetPayload<GameNotification>().Message);

        var result = await reader.ReceiveAsync<NetworkMessage>().WaitAsync(timeout);
        Assert.Equal(MessageType.GameResult, result.Type);
        Assert.Equal(3, result.GetPayload<GameResult>().RoundCount);
    }
}
