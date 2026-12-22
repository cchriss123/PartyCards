using System.Net.Sockets;
using PartyCards.Interactions;
using PartyCards.Networking.Protocol;
using PartyCards.Presentation;

namespace PartyCards.Networking;

public sealed class GameClient(string host, int port, IGameUi ui)
{
    public async Task RunAsync()
    {
        using var client = new TcpClient();

        await client.ConnectAsync(host, port);

        using var connection = new NetworkConnection(client);

        while (true)
        {
            NetworkMessage message;

            try
            {
                message = await connection.ReceiveAsync<NetworkMessage>();
            }
            catch (EndOfStreamException)
            {
                return;
            }

            await HandleMessageAsync(message, connection);
        }
    }

    private async Task HandleMessageAsync(NetworkMessage message, NetworkConnection connection)
    {
        switch (message.Type)
        {
            case MessageType.SelectionRequest:
            {
                var request = message.GetPayload<SelectionRequest>();
                var index = await ui.SelectIndexAsync(request);
                    
                await connection.SendAsync(NetworkMessage.Create(MessageType.SelectionResponse, index));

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
            {
                var notification = message.GetPayload<GameNotification>();
                ui.ShowNotification(notification);
                break;
            }
            case MessageType.Warning:
                ui.ShowWarning(message.GetPayload<string>());
                break;
            case MessageType.GameResult:
            {
                ui.ShowGameResult(message.GetPayload<GameResult>());
                break;
            }

            default:
                throw new InvalidDataException($"Unexpected message type: {message.Type}");
        }
    }
}