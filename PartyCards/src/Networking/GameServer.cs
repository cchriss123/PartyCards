using System.Net;
using System.Net.Sockets;

namespace PartyCards.Networking;

public sealed class GameServer(int port) : IDisposable
{
    private readonly List<NetworkConnection> _connections = [];

    public async Task<IReadOnlyList<NetworkConnection>> AcceptConnectionsAsync(
        int expectedClients)
    {
        if (expectedClients == 0)
            return _connections.AsReadOnly();

        using var listener = new TcpListener(IPAddress.Any, port);
        listener.Start();

        while (_connections.Count < expectedClients)
        {
            var client = await listener.AcceptTcpClientAsync();
            _connections.Add(new NetworkConnection(client));

            Console.WriteLine($"Connected: {_connections.Count}/{expectedClients}");
        }

        return _connections.AsReadOnly();
    }

    public void Dispose()
    {
        foreach (var connection in _connections)
        {
            connection.Dispose();
        }
    }
}