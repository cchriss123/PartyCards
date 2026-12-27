using System.Net.Sockets;
using System.Text.Json;

namespace PartyCards.Networking;

public sealed class NetworkConnection : IDisposable
{
    private readonly TcpClient _client;
    private readonly StreamReader _reader;
    private readonly StreamWriter _writer;

    public NetworkConnection(TcpClient client)
    {
        _client = client;

        var stream = client.GetStream();

        _reader = new StreamReader(stream);
        _writer = new StreamWriter(stream)
        {
            AutoFlush = true
        };
    }

    public async Task SendAsync<T>(T message)
    {
        var json = JsonSerializer.Serialize(message);

        await _writer.WriteLineAsync(json);
    }

    public async Task<T> ReceiveAsync<T>(CancellationToken cancellationToken = default)
    {
        var json = await _reader.ReadLineAsync(cancellationToken);

        if (json is null)
        {
            throw new EndOfStreamException("Connection closed.");
        }

        return JsonSerializer.Deserialize<T>(json) ?? throw new JsonException("Invalid message.");
    }

    // Use only while this peer is expected to wait silently for our next message.
    public async Task WaitForDisconnectAsync(CancellationToken cancellationToken)
    {
        var buffer = new byte[1];
        int received = await _client.Client.ReceiveAsync(
            buffer.AsMemory(), SocketFlags.Peek, cancellationToken);

        if (received == 0)
            throw new EndOfStreamException("Connection closed.");

        throw new InvalidDataException("Unexpected message while waiting for input.");
    }

    public void Dispose()
    {
        _client.Dispose();
        _reader.Dispose();
        _writer.Dispose();
    }
}