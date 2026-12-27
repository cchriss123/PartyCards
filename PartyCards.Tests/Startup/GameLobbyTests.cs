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

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RegistrationTimesOutWaitingForConnectionsOrNames(bool connected)
    {
        using var server = new GameServer(0);
        server.Start();
        using var client = new TcpClient();
        if (connected)
            await client.ConnectAsync(IPAddress.Loopback, server.Port).WaitAsync(Timeout);

        var registration = GameLobby.CreatePlayersAsync(server, botCount: 3, humanCount: 1,
            registrationTimeout: TimeSpan.FromMilliseconds(500));

        var error = await Assert.ThrowsAsync<TimeoutException>(() => registration.WaitAsync(Timeout));
        Assert.Contains("join", error.Message);
        Assert.True(registration.IsFaulted);
    }

    [Theory]
    [InlineData(false, 2)]
    [InlineData(true, 2)]
    [InlineData(false, 3)]
    [InlineData(true, 3)]
    public async Task DisconnectCancelsOtherRegistrations(bool sentName, int humanCount)
    {
        using var server = new GameServer(0);
        server.Start();
        int port = server.Port;
        var registration = GameLobby.CreatePlayersAsync(server, 4 - humanCount, humanCount);

        using var firstClient = new TcpClient();
        await firstClient.ConnectAsync(IPAddress.Loopback, port).WaitAsync(Timeout);
        using var first = new NetworkConnection(firstClient);
        await ExpectNameRequestAsync(first);

        if (sentName)
        {
            await first.SendAsync(NetworkMessage.Create(MessageType.TextResponse, "Alex"));
            var status = await first.ReceiveAsync<NetworkMessage>().WaitAsync(Timeout);
            Assert.Equal(MessageType.Status, status.Type);
        }

        // The second name is pending. With three players an accept is pending too.
        using var secondClient = new TcpClient();
        await secondClient.ConnectAsync(IPAddress.Loopback, port).WaitAsync(Timeout);
        using var second = new NetworkConnection(secondClient);
        await ExpectNameRequestAsync(second);

        firstClient.Client.Shutdown(SocketShutdown.Send);
        await Assert.ThrowsAsync<EndOfStreamException>(() => registration.WaitAsync(Timeout));
    }

    private static async Task ExpectNameRequestAsync(NetworkConnection connection)
    {
        var message = await connection.ReceiveAsync<NetworkMessage>().WaitAsync(Timeout);

        Assert.Equal(MessageType.TextRequest, message.Type);
        Assert.False(string.IsNullOrWhiteSpace(message.GetPayload<TextRequest>().Prompt));
    }
}
