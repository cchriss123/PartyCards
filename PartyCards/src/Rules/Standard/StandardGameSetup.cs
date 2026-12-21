using PartyCards.Models;
using PartyCards.Phases;

namespace PartyCards.Rules.Standard;

public static class StandardGameSetup
{
    public static async Task SetupAsync(GameState state, int handSize)
    {
        foreach (var deck in state.Decks.Values)
        {
            deck.Shuffle();
        }

        await new RefillPhase(CardType.Red, handSize).ExecuteAsync(state);

        state.JudgeIndex = Random.Shared.Next(state.Players.Count);
    }
}