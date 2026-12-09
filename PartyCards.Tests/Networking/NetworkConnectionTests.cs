using System.Net;
using System.Net.Sockets;
using PartyCards.Models;
using PartyCards.Networking;

namespace PartyCards.Tests.Networking;

public class NetworkConnectionTests
{
    [Fact]
    public async Task Connection_CanSendAndReceiveCard()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();

        var port = ((IPEndPoint)listener.LocalEndpoint).Port;

        using var client = new TcpClient();
        await client.ConnectAsync(IPAddress.Loopback, port);

        using var serverClient = await listener.AcceptTcpClientAsync();

        using var clientConnection = new NetworkConnection(client);
        using var serverConnection = new NetworkConnection(serverClient);

        var card = new Card("Banana", CardType.Red);

        await clientConnection.SendAsync(card);

        var receivedCard = await serverConnection
            .ReceiveAsync<Card>()
            .WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Equal(card.Text, receivedCard.Text);
        Assert.Equal(card.Type, receivedCard.Type);
    }
}