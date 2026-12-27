using PartyCards.Networking.Protocol;
using PartyCards.PlayerControllers;
using PartyCards.PlayerInteractions;

namespace PartyCards.Networking;

public sealed class NetworkPlayerController(NetworkConnection connection) : IPlayerController
{
    public async Task<IReadOnlyList<int>> SelectIndexesAsync(SelectionRequest request)
    {
        request.ValidateSelectionCount();

        await connection.SendAsync(
            NetworkMessage.Create(MessageType.SelectionRequest, request));

        var indexes = await ReceiveResponseAsync<int[]>(MessageType.SelectionResponse);

        if (indexes.Length == request.SelectionCount
            && indexes.All(index => index >= 0 && index < request.CardOptions.Count)
            && indexes.Distinct().Count() == indexes.Length)
        {
            return indexes;
        }

        var warning = request.SelectionCount == 1
            ? "Invalid selection. The first card was selected for you."
            : $"Invalid selection. The first {request.SelectionCount} cards were selected for you.";

        await connection.SendAsync(NetworkMessage.Create(MessageType.Warning, warning));
        
        return [.. Enumerable.Range(0, request.SelectionCount)];
    }

    public Task<string> EnterTextAsync(TextRequest request) =>
        EnterTextAsync(request, CancellationToken.None);

    public async Task<string> EnterTextAsync(TextRequest request, CancellationToken cancellationToken)
    {
        await connection.SendAsync(
            NetworkMessage.Create(MessageType.TextRequest, request));

        var text = await ReceiveResponseAsync<string>(MessageType.TextResponse, cancellationToken);

        return string.IsNullOrWhiteSpace(text) 
            ? throw new InvalidDataException("The player sent an empty response.") 
            : text;
    }

    private async Task<T> ReceiveResponseAsync<T>(
        MessageType expectedType, CancellationToken cancellationToken = default)
    {
        var response = await connection.ReceiveAsync<NetworkMessage>(cancellationToken);

        if (response.Type != expectedType)
            throw new InvalidDataException(
                $"Expected {expectedType}, received {response.Type}.");

        return response.GetPayload<T>();
    }

    public Task SetStatusAsync(string message)
    {
        return connection.SendAsync(NetworkMessage.Create(MessageType.Status, message));
    }

    public Task ShowGameInfoAsync(GameInfo info)
    {
        return connection.SendAsync(NetworkMessage.Create(MessageType.GameInfo, info));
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
