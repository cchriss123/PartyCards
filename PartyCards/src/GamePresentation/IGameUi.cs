using PartyCards.PlayerInteractions;

namespace PartyCards.GamePresentation;

public interface IGameUi
{
    Task<IReadOnlyList<int>> SelectIndexesAsync(SelectionRequest request);
    Task<string> EnterTextAsync(TextRequest request, CancellationToken cancellationToken = default);
    void ShowWarning(string message);
    void ShowNotification(GameNotification notification);
    void ShowGameResult(GameResult result);
    void SetStatus(string? message);
}
