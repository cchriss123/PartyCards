using PartyCards.Models;

namespace PartyCards.Phases;

public sealed class DiscardSubmissionsPhase(CardType cardType) : IGamePhase
{
    public Task ExecuteAsync(GameState state)
    {
        // Keep the submissions available for judging until SelectWinnerPhase clears them.
        var playedCards = state.Submissions.SelectMany(submission => submission.Cards);
        state.Decks[cardType].Discard(playedCards.Where(card => card.Type == cardType));

        return Task.CompletedTask;
    }
}
