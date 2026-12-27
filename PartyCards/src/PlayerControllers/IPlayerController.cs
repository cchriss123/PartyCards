using PartyCards.PlayerInteractions;

namespace PartyCards.PlayerControllers;

public interface IPlayerController
{
    Task<IReadOnlyList<int>> SelectIndexesAsync(SelectionRequest request);
    Task<string> EnterTextAsync(TextRequest request);
    Task NotifyAsync(GameNotification notification);
    Task ShowGameResultAsync(GameResult result);
    Task SetStatusAsync(string message);
}

