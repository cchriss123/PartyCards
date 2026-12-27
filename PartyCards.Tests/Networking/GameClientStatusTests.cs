using System.Net;
using System.Net.Sockets;
using PartyCards.Networking;
using PartyCards.Networking.Protocol;
using PartyCards.GamePresentation;
using PartyCards.PlayerInteractions;

namespace PartyCards.Tests.Networking;

public class GameClientStatusTests
{
    [Fact]
    public async Task StatusIsReplacedAndClearedBeforeNotificationsWarningsAndResults()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();

        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        var ui = new RecordingUi();
        var client = new GameClient("127.0.0.1", port, ui);
        var timeout = TimeSpan.FromSeconds(5);
        var clientTask = client.RunAsync();

        using var socket = await listener.AcceptTcpClientAsync().WaitAsync(timeout);
        using var connection = new NetworkConnection(socket);

        await connection.SendAsync(NetworkMessage.Create(MessageType.Status, "First"));
        await connection.SendAsync(NetworkMessage.Create(MessageType.Status, "Second"));
        await connection.SendAsync(NetworkMessage.Create(
            MessageType.GameNotification, new GameNotification("Cards played", [])));

        await connection.SendAsync(NetworkMessage.Create(MessageType.Status, "Third"));
        await connection.SendAsync(NetworkMessage.Create(MessageType.Warning, "Warning"));

        await connection.SendAsync(NetworkMessage.Create(MessageType.Status, "Fourth"));
        await connection.SendAsync(NetworkMessage.Create(MessageType.GameResult, new GameResult(1, [])));

        await clientTask.WaitAsync(timeout);

        var expected = new[] { "First", "Second", "Cards played", "Third", "Warning", "Fourth", "Result" };
        Assert.Equal(expected, ui.Events);
        Assert.Null(ui.Status);
    }

    private sealed class RecordingUi : IGameUi
    {
        public string? Status { get; private set; }
        public List<string> Events { get; } = [];

        public void SetStatus(string? message)
        {
            Status = message;
            if (message is not null)
                Events.Add(message);
        }

        public void ShowNotification(GameNotification notification)
        {
            Assert.Null(Status);
            Events.Add(notification.Message);
        }

        public void ShowWarning(string message)
        {
            Assert.Null(Status);
            Events.Add(message);
        }

        public void ShowGameResult(GameResult result)
        {
            Assert.Null(Status);
            Events.Add("Result");
        }

        public Task<IReadOnlyList<int>> SelectIndexesAsync(SelectionRequest request) =>
            throw new InvalidOperationException("Unexpected selection request.");

        public Task<string> EnterTextAsync(TextRequest request, CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("Unexpected text request.");
    }
}
