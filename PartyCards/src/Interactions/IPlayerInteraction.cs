namespace PartyCards.Interactions;

public interface IPlayerInteraction
{
    Task<int> SelectIndexAsync(SelectionRequest request);
    Task<string> EnterTextAsync(TextRequest request);
    Task NotifyAsync(GameNotification notification);
    Task ShowGameResultAsync(GameResult result);
    Task SetStatusAsync(string message);
}