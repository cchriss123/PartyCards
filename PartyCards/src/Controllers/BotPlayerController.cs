using PartyCards.Models;

namespace PartyCards.Controllers;

public sealed class BotPlayerController : IPlayerController
{
    public Task<int> ChooseCardIndexAsync(
        IReadOnlyList<Card> hand,
        IReadOnlyList<Card> activeCards)
    {
        return Task.FromResult(0);
    }

    public Task<int> ChooseWinnerIndexAsync(
        IReadOnlyList<Card> submittedCards,
        IReadOnlyList<Card> activeCards)
    {
        return Task.FromResult(0);
    }
}