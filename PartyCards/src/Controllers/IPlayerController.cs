using PartyCards.Models;

namespace PartyCards.Controllers;

public interface IPlayerController
{
    Task<int> ChooseCardAsync(IReadOnlyList<Card> hand, IReadOnlyList<Card> activeCards);

    Task<int> ChooseWinnerAsync(IReadOnlyList<Card> submittedCards, IReadOnlyList<Card> activeCards);
}