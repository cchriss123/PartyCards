using System.Net;
using System.Net.Sockets;
using PartyCards.Interactions;
using PartyCards.Networking;
using PartyCards.Networking.Protocol;
using PartyCards.Startup;

namespace PartyCards.Tests.Startup;

public class GameLobbyTests
{
    [Fact]
    public async Task PlayersCanRegisterConcurrentlyAndKeepTheirConnectionOrder()
    {
        using var server = new GameServer(port: 0);
        server.Start();

        var timeout = TimeSpan.FromSeconds(5);
        var lobby = GameLobby.CreatePlayersAsync(server, botCount: 2, humanCount: 2);

        // The first player gets a prompt before the second player connects.
        using var firstClient = new TcpClient();
        await firstClient.ConnectAsync(IPAddress.Loopback, server.Port).WaitAsync(timeout);
        using var first = new NetworkConnection(firstClient);
        await ExpectNamePromptAsync(first, timeout);

        // The second player gets a prompt while the first is still typing.
        using var secondClient = new TcpClient();
        await secondClient.ConnectAsync(IPAddress.Loopback, server.Port).WaitAsync(timeout);
        using var second = new NetworkConnection(secondClient);
        await ExpectNamePromptAsync(second, timeout);

        await second.SendAsync(NetworkMessage.Create(MessageType.TextResponse, "Sam"));
        var status = await second.ReceiveAsync<NetworkMessage>().WaitAsync(timeout);
        Assert.Equal(MessageType.Status, status.Type);
        Assert.False(lobby.IsCompleted);

        await first.SendAsync(NetworkMessage.Create(MessageType.TextResponse, "Chris"));
        var players = await lobby.WaitAsync(timeout);

        Assert.Equal(4, players.Count);
        Assert.Equal("Chris", players[0].Name);
        Assert.Equal("Sam", players[1].Name);
    }

    private static async Task ExpectNamePromptAsync(NetworkConnection connection, TimeSpan timeout)
    {
        var message = await connection.ReceiveAsync<NetworkMessage>().WaitAsync(timeout);
        Assert.Equal(MessageType.TextRequest, message.Type);
        Assert.Equal("Enter your name:", message.GetPayload<TextRequest>().Prompt);
    }

    [Fact]
    public void BotGameCanBeCreatedWithoutAServer()
    {
        var bots = GameLobby.CreateBots(4);

        Assert.Equal(4, bots.Count);
        Assert.Equal(4, bots.Select(bot => bot.Name).Distinct().Count());
    }
}
