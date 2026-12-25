namespace PartyCards.Interactions;

public interface IPlayerInteraction
{
    Task<IReadOnlyList<int>> SelectIndexesAsync(SelectionRequest request);
    Task<string> EnterTextAsync(TextRequest request);
    Task NotifyAsync(GameNotification notification);
    Task ShowGameResultAsync(GameResult result);
    Task SetStatusAsync(string message);
}
