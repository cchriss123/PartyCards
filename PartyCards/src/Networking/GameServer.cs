using System.Net;
using System.Net.Sockets;

namespace PartyCards.Networking;

public sealed class GameServer(int port, bool allowOtherDevices = false) : IDisposable
{
    private readonly List<NetworkConnection> _connections = [];
    private readonly TcpListener _listener = new(
        allowOtherDevices ? IPAddress.Any : IPAddress.Loopback, port);

    public void Start()
    {
        _listener.Start();
    }

    public async Task<IReadOnlyList<NetworkConnection>> AcceptConnectionsAsync(int expectedClients)
    {
        while (_connections.Count < expectedClients)
        {
            var client = await _listener.AcceptTcpClientAsync();
            _connections.Add(new NetworkConnection(client));

            Console.WriteLine($"Connected: {_connections.Count}/{expectedClients}");
        }

        // All seats are taken. Keep the existing connections open for the game.
        _listener.Stop();
        return _connections.AsReadOnly();
    }

    public void Dispose()
    {
        _listener.Dispose();

        foreach (var connection in _connections)
        {
            connection.Dispose();
        }
    }
}