using PartyCards.Models;

namespace PartyCards.Phases;

public sealed class DrawCardsPhase(
    CardType cardType,
    int cardCount,
    Func<GameState, Task>? onDrawAsync = null) : IGamePhase
{
    public Task ExecuteAsync(GameState state)
    {
        state.ActiveCards.Clear();

        var deck = state.Decks[cardType];

        for (var i = 0; i < cardCount; i++)
        {
            state.ActiveCards.Add(deck.Draw());
        }

        return onDrawAsync?.Invoke(state) ?? Task.CompletedTask;
    }
}

