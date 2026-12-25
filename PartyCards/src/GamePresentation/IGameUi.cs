using PartyCards.Interactions;

namespace PartyCards.GamePresentation;

public interface IGameUi
{
    Task<int> SelectIndexAsync(SelectionRequest request);
    Task<string> EnterTextAsync(TextRequest request);
    void ShowWarning(string message);
    void ShowNotification(GameNotification notification);
    void ShowGameResult(GameResult result);
    void SetStatus(string? message);
}