using System.Net;
using System.Net.Sockets;

namespace PartyCards.Networking;

public sealed class GameServer(int port, bool allowOtherDevices = false) : IDisposable
{
    private readonly List<NetworkConnection> _connections = [];
    private readonly TcpListener _listener = new(
        allowOtherDevices ? IPAddress.Any : IPAddress.Loopback, port);

    public int Port => ((IPEndPoint)_listener.LocalEndpoint).Port;

    public void Start()
    {
        _listener.Start();
    }

    public async Task<NetworkConnection> AcceptConnectionAsync(
        CancellationToken cancellationToken = default)
    {
        var client = await _listener.AcceptTcpClientAsync(cancellationToken);
        var connection = new NetworkConnection(client);
        _connections.Add(connection);

        return connection;
    }

    public void StopAcceptingConnections()
    {
        _listener.Stop();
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