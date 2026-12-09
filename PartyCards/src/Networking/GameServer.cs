using System.Net;
using System.Net.Sockets;

namespace PartyCards.Networking;

public sealed class GameServer(int port)
{
    public async Task RunAsync(int expectedClients)
    {
        using var listener = new TcpListener(IPAddress.Any, port);
        listener.Start();

        var connections = new List<NetworkConnection>();

        try
        {
            while (connections.Count < expectedClients)
            {
                var client = await listener.AcceptTcpClientAsync();
                connections.Add(new NetworkConnection(client));

                Console.WriteLine(
                    $"Connected: {connections.Count}/{expectedClients}");
            }

            Console.WriteLine("All clients connected.");

            // Game initialization will happen here.
        }
        finally
        {
            foreach (var connection in connections)
            {
                connection.Dispose();
            }
        }
    }
}