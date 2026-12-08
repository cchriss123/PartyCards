using PartyCards.Models;

namespace PartyCards.Controllers;

public interface IPlayerController
{
    Task<int> ChooseCardIndexAsync(
        IReadOnlyList<Card> hand,
        IReadOnlyList<Card> activeCards);

    Task<int> ChooseWinnerIndexAsync(
        IReadOnlyList<Card> submittedCards,
        IReadOnlyList<Card> activeCards);
}