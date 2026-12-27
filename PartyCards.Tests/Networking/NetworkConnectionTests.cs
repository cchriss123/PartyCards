using System.Net;
using System.Net.Sockets;
using PartyCards.Models;
using PartyCards.Networking;
using PartyCards.Networking.Protocol;
using PartyCards.PlayerInteractions;

namespace PartyCards.Tests.Networking;

public class NetworkConnectionTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    [Fact]
    public async Task SendAsync_PreservesCardOptionsAndSelectionOrderInBothDirections()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;

        using var clientSocket = new TcpClient();
        await clientSocket.ConnectAsync(IPAddress.Loopback, port).WaitAsync(Timeout);
        using var serverSocket = await listener.AcceptTcpClientAsync().WaitAsync(Timeout);
        using var client = new NetworkConnection(clientSocket);
        using var server = new NetworkConnection(serverSocket);

        var request = new SelectionRequest(
            "Choose two cards",
            [
                new Card("Fire", CardType.Red),
                new Card("Ice", CardType.Red),
                new Card("Water", CardType.Red)
            ],
            [new Card("Dangerous", CardType.Green)],
            SelectionCount: 2);

        await server.SendAsync(NetworkMessage.Create(MessageType.SelectionRequest, request));
        var incoming = await client.ReceiveAsync<NetworkMessage>().WaitAsync(Timeout);

        Assert.Equal(MessageType.SelectionRequest, incoming.Type);
        var received = incoming.GetPayload<SelectionRequest>();
        Assert.Equal(2, received.SelectionCount);
        Assert.Equal(new[] { "Fire", "Ice", "Water" }, received.CardOptions.Select(card => card.Text));
        Assert.Equal("Dangerous", Assert.Single(received.ContextCards).Text);

        await client.SendAsync(NetworkMessage.Create(MessageType.SelectionResponse, new[] { 2, 0 }));
        var response = await server.ReceiveAsync<NetworkMessage>().WaitAsync(Timeout);

        Assert.Equal(MessageType.SelectionResponse, response.Type);
        Assert.Equal(new[] { 2, 0 }, response.GetPayload<int[]>());
    }

    [Fact]
    public async Task ReceiveAsync_ThrowsEndOfStreamExceptionWhenPeerStopsSending()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;

        using var client = new TcpClient();
        await client.ConnectAsync(IPAddress.Loopback, port).WaitAsync(Timeout);
        using var socket = await listener.AcceptTcpClientAsync().WaitAsync(Timeout);
        using var connection = new NetworkConnection(socket);

        client.Client.Shutdown(SocketShutdown.Send);

        await Assert.ThrowsAsync<EndOfStreamException>(
            () => connection.ReceiveAsync<NetworkMessage>().WaitAsync(Timeout));
    }
}
