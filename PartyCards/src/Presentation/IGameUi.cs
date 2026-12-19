using PartyCards.Models.Requests;

namespace PartyCards.Presentation;

public interface IGameUi
{
    Task<int> SelectIndexAsync(SelectionRequest request);
    Task<string> EnterTextAsync(TextRequest request);
    void ShowMessage(string message);
    
}