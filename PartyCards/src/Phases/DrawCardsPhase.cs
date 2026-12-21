using PartyCards.Interactions;
using PartyCards.Models;

namespace PartyCards.Phases;

public sealed class DrawCardsPhase(CardType cardType, int cardCount) : IGamePhase
{
    public Task ExecuteAsync(GameState state)
    {
        state.ActiveCards.Clear();

        var deck = state.Decks[cardType];

        for (var i = 0; i < cardCount; i++)
        {
            state.ActiveCards.Add(deck.Draw());
        }

        var notification = new GameNotification(
            "You are the judge. Waiting for submissions...",
            [.. state.ActiveCards]);

        return state.Judge.Interaction.NotifyAsync(notification);
    }
}
