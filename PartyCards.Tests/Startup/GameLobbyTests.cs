using System.Net;
using System.Net.Sockets;
using PartyCards.Networking;
using PartyCards.Networking.Protocol;
using PartyCards.PlayerControllers;
using PartyCards.PlayerInteractions;
using PartyCards.Startup;

namespace PartyCards.Tests.Startup;

public class GameLobbyTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    [Fact]
    public void CreateBots_ContinuesNumberingAfterExistingPlayers()
    {
        var bots = GameLobby.CreateBots(botCount: 2, firstId: 2);

        Assert.Equal(new[] { "Bot 3", "Bot 4" }, bots.Select(bot => bot.Name));
        Assert.All(bots, bot => Assert.IsType<BotPlayerController>(bot.Controller));
    }

    [Fact]
    public async Task CreatePlayersAsync_RegistersPlayersConcurrentlyAndKeepsConnectionOrder()
    {
        using var server = new GameServer(port: 0);
        server.Start();
        int port = server.Port;

        var registration = GameLobby.CreatePlayersAsync(server, botCount: 2, humanCount: 2);

        using var firstClient = new TcpClient();
        await firstClient.ConnectAsync(IPAddress.Loopback, port).WaitAsync(Timeout);
        using var first = new NetworkConnection(firstClient);
        await ExpectNameRequestAsync(first);

        // The second player can register while the first is still typing.
        using var secondClient = new TcpClient();
        await secondClient.ConnectAsync(IPAddress.Loopback, port).WaitAsync(Timeout);
        using var second = new NetworkConnection(secondClient);
        await ExpectNameRequestAsync(second);

        await second.SendAsync(NetworkMessage.Create(MessageType.TextResponse, "Sam"));
        var status = await second.ReceiveAsync<NetworkMessage>().WaitAsync(Timeout);
        Assert.Equal(MessageType.Status, status.Type);
        Assert.False(registration.IsCompleted);

        await first.SendAsync(NetworkMessage.Create(MessageType.TextResponse, "Chris"));
        var players = await registration.WaitAsync(Timeout);

        Assert.Equal(new[] { "Chris", "Sam", "Bot 3", "Bot 4" },
            players.Select(player => player.Name));
    }

    private static async Task ExpectNameRequestAsync(NetworkConnection connection)
    {
        var message = await connection.ReceiveAsync<NetworkMessage>().WaitAsync(Timeout);

        Assert.Equal(MessageType.TextRequest, message.Type);
        Assert.False(string.IsNullOrWhiteSpace(message.GetPayload<TextRequest>().Prompt));
    }
}
