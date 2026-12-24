using PartyCards.Interactions;
using PartyCards.Networking.Protocol;

namespace PartyCards.Networking;

public sealed class NetworkInteraction(NetworkConnection connection) : IPlayerInteraction
{
    public async Task<int> SelectIndexAsync(SelectionRequest request)
    {
        if (request.CardOptions.Count == 0)
            throw new InvalidOperationException("No cards are available to choose from.");

        await connection.SendAsync(
            NetworkMessage.Create(MessageType.SelectionRequest, request));

        var index = await ReceiveResponseAsync<int>(MessageType.SelectionResponse);

        if (index >= 0 && index < request.CardOptions.Count)
            return index;

        await connection.SendAsync(
            NetworkMessage.Create(
                MessageType.Warning,
                "Invalid selection. The first card was selected for you."));
        return 0;
    }

    public async Task<string> EnterTextAsync(TextRequest request)
    {
        await connection.SendAsync(
            NetworkMessage.Create(MessageType.TextRequest, request));

        var text = await ReceiveResponseAsync<string>(MessageType.TextResponse);

        if (string.IsNullOrWhiteSpace(text))
            throw new InvalidDataException("The player sent an empty response.");

        return text;
    }

    private async Task<T> ReceiveResponseAsync<T>(MessageType expectedType)
    {
        var response = await connection.ReceiveAsync<NetworkMessage>();

        if (response.Type != expectedType)
            throw new InvalidDataException(
                $"Expected {expectedType}, received {response.Type}.");

        return response.GetPayload<T>();
    }

    public Task SetStatusAsync(string message)
    {
        return connection.SendAsync(NetworkMessage.Create(MessageType.Status, message));
    }

    public Task ShowGameResultAsync(GameResult result)
    {
        return connection.SendAsync(NetworkMessage.Create(MessageType.GameResult, result));
    }

    public Task NotifyAsync(GameNotification notification)
    {
        return connection.SendAsync(NetworkMessage.Create(MessageType.GameNotification, notification));
    }
}
