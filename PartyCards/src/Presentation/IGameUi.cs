using PartyCards.Models.Interactions;

namespace PartyCards.Presentation;

public interface IGameUi
{
    Task<int> SelectIndexAsync(SelectionRequest request);
    Task<string> EnterTextAsync(TextRequest request);
    void ShowWarning(string message);
    void ShowNotification(GameNotification notification);
    
}