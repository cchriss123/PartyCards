using System.Net.Sockets;
using PartyCards.Networking.Protocol;
using PartyCards.GamePresentation;
using PartyCards.PlayerInteractions;

namespace PartyCards.Networking;

public sealed class GameClient(string host, int port, IGameUi ui)
{
    public async Task RunAsync()
    {
        using var client = new TcpClient();

        await ConnectAsync(client);

        using var connection = new NetworkConnection(client);

        try
        {
            while (true)
            {
                var message = await connection.ReceiveAsync<NetworkMessage>();

                if (message.Type == MessageType.Status)
                {
                    ui.SetStatus(message.GetPayload<string>());
                    continue;
                }

                ui.SetStatus(null);

                if (message.Type == MessageType.GameResult)
                {
                    ui.ShowGameResult(message.GetPayload<GameResult>());
                    return;
                }

                await HandleMessageAsync(message, connection);
            }
        }
        finally
        {
            ui.SetStatus(null);
        }
    }

    private async Task ConnectAsync(TcpClient client)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

        try
        {
            await client.ConnectAsync(host, port, timeout.Token);
        }
        catch (OperationCanceledException) when (timeout.IsCancellationRequested)
        {
            throw new TimeoutException($"Could not connect to {host} within five seconds.");
        }
        catch (SocketException error)
        {
            throw new IOException(
                $"Could not connect to {host}. Check the address and that a game is waiting for players.", error);
        }
    }

    private async Task HandleMessageAsync(NetworkMessage message, NetworkConnection connection)
    {
        switch (message.Type)
        {
            case MessageType.SelectionRequest:
            {
                var request = message.GetPayload<SelectionRequest>();
                var indexes = await ui.SelectIndexesAsync(request);
                await connection.SendAsync(NetworkMessage.Create(MessageType.SelectionResponse, indexes));
                break;
            }

            case MessageType.TextRequest:
            {
                var request = message.GetPayload<TextRequest>();
                var text = await ui.EnterTextAsync(request);
                await connection.SendAsync(NetworkMessage.Create(MessageType.TextResponse, text));
                break;
            }

            case MessageType.GameNotification:
                ui.ShowNotification(message.GetPayload<GameNotification>());
                break;

            case MessageType.Warning:
                ui.ShowWarning(message.GetPayload<string>());
                break;

            default:
                throw new InvalidDataException($"Unexpected message type: {message.Type}");
        }
    }
}
