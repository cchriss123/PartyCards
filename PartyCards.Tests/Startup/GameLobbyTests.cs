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
    public async Task CreatePlayersAsync_RegistersConcurrentlyAndKeepsConnectionOrder()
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

        Assert.Equal(["Chris", "Sam", "Bot 3", "Bot 4"],
            players.Select(player => player.Name));
        Assert.All(players.Take(2), player => Assert.IsType<NetworkPlayerController>(player.Controller));
        Assert.All(players.Skip(2), player => Assert.IsType<BotPlayerController>(player.Controller));
    }

    private static async Task ExpectNameRequestAsync(NetworkConnection connection)
    {
        var message = await connection.ReceiveAsync<NetworkMessage>().WaitAsync(Timeout);

        Assert.Equal(MessageType.TextRequest, message.Type);
        Assert.False(string.IsNullOrWhiteSpace(message.GetPayload<TextRequest>().Prompt));
    }
}
