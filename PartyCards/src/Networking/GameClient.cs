using System.Net.Sockets;

namespace PartyCards.Networking;

public sealed class GameClient(string host, int port)
{
    public async Task RunAsync()
    {
        using var client = new TcpClient();

        await client.ConnectAsync(host, port);

        using var connection = new NetworkConnection(client);

        Console.WriteLine("Connected to server.");

        // Message handling will happen here.
    }
}