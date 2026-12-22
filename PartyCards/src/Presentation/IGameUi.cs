using PartyCards.Interactions;
using PartyCards.Models;

namespace PartyCards.Presentation;

public interface IGameUi
{
    Task<int> SelectIndexAsync(SelectionRequest request);
    Task<string> EnterTextAsync(TextRequest request);
    void ShowWarning(string message);
    void ShowNotification(GameNotification notification);
    GameNotification CreateGameSummary(GameState state, Func<Player, int> getScore);

}