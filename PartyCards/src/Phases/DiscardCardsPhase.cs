using PartyCards.Models;

namespace PartyCards.Phases;

public sealed class DiscardCardsPhase(Func<GameState, bool> shouldDiscard, Func<Player, Task<IReadOnlyList<Card>>> selectDiscardCardsAsync) : IGamePhase
{
    public async Task ExecuteAsync(GameState state)
    {
        if (!shouldDiscard(state))
            return;
        
        var tasks = state.Players.Select(selectDiscardCardsAsync);
        var selections = await Task.WhenAll(tasks);

        for (int i = 0; i < state.Players.Count; i++)
        {
            var player = state.Players[i];
            var cards = selections[i];

            player.RemoveCardsFromHand(cards);
        }
    }
}