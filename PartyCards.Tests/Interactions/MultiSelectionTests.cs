using System.Net;
using System.Net.Sockets;
using PartyCards.Models;
using PartyCards.Networking;
using PartyCards.Networking.Protocol;
using PartyCards.GamePresentation;
using PartyCards.PlayerControllers;
using PartyCards.PlayerInteractions;

namespace PartyCards.Tests.Interactions;

// Console input and output are shared across the whole test process.
[CollectionDefinition("Console selection", DisableParallelization = true)]
public sealed class ConsoleSelectionCollection { }

[Collection("Console selection")]
public class MultiSelectionTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    private static SelectionRequest CreateRequest(int count) =>
        new("Choose cards",
            [
                new Card("A", CardType.Red),
                new Card("B", CardType.Red),
                new Card("C", CardType.Red),
                new Card("D", CardType.Red)
            ],
            [], SelectionCount: count);

    [Fact]
    public async Task BotChoosesTheFirstThreeDistinctCards()
    {
        var indices = await new BotPlayerController().SelectIndexesAsync(CreateRequest(3));

        Assert.Equal(new[] { 0, 1, 2 }, indices);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(5)]
    public void ImpossibleSelectionCountIsRejected(int count)
    {
        var request = CreateRequest(count);

        Assert.Throws<InvalidOperationException>(request.ValidateSelectionCount);
    }

    [Fact]
    public async Task ClientRetriesLocallyAndReturnsOriginalIndicesInSelectionOrder()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;

        var originalInput = Console.In;
        var originalOutput = Console.Out;
        using var input = new StringReader("3\n3\nwrong\n0\n5\n4\n1\n2\n");
        using var output = new StringWriter();

        try
        {
            Console.SetIn(input);
            Console.SetOut(output);

            var client = new GameClient("127.0.0.1", port, new ConsoleUi());
            var clientTask = client.RunAsync();
            using var socket = await listener.AcceptTcpClientAsync().WaitAsync(Timeout);
            using var connection = new NetworkConnection(socket);
            var player = new NetworkPlayerController(connection);

            var choices = await player.SelectIndexesAsync(CreateRequest(3)).WaitAsync(Timeout);
            Assert.Equal(new[] { 2, 3, 0 }, choices);

            // The next prompt must still receive its own response.
            var single = await player.SelectIndexesAsync(CreateRequest(1)).WaitAsync(Timeout);
            Assert.Equal(1, Assert.Single(single));

            await player.ShowGameResultAsync(new GameResult(1, []));
            await clientTask.WaitAsync(Timeout);
        }
        finally
        {
            Console.SetIn(originalInput);
            Console.SetOut(originalOutput);
        }
    }

    [Theory]
    [InlineData(new int[] { 2 })]
    [InlineData(new int[] { 2, 1, 0 })]
    [InlineData(new int[] { 2, 2 })]
    [InlineData(new int[] { -1, 1 })]
    [InlineData(new int[] { 2, 4 })]
    public async Task InvalidResponseWarnsPlayerAndFallsBackToFirstTwoCards(int[] response)
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;

        using var client = new TcpClient();
        await client.ConnectAsync(IPAddress.Loopback, port).WaitAsync(Timeout);
        using var remote = new NetworkConnection(client);
        using var socket = await listener.AcceptTcpClientAsync().WaitAsync(Timeout);
        using var connection = new NetworkConnection(socket);
        var player = new NetworkPlayerController(connection);

        var pending = player.SelectIndexesAsync(CreateRequest(2));
        var request = await remote.ReceiveAsync<NetworkMessage>().WaitAsync(Timeout);
        Assert.Equal(MessageType.SelectionRequest, request.Type);
        Assert.Equal(2, request.GetPayload<SelectionRequest>().SelectionCount);

        await remote.SendAsync(NetworkMessage.Create(MessageType.SelectionResponse, response));

        var indices = await pending.WaitAsync(Timeout);
        Assert.Equal(new[] { 0, 1 }, indices);
        var warning = await remote.ReceiveAsync<NetworkMessage>().WaitAsync(Timeout);
        Assert.Equal(MessageType.Warning, warning.Type);
    }
}
