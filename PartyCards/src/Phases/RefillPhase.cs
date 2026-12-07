using PartyCards.Models;

namespace PartyCards.Phases;

public sealed class RefillPhase(CardType cardType, int handSize) : IGamePhase
{
    public Task ExecuteAsync(GameState state)
    {
        var deck = state.Decks[cardType];

        foreach (var player in state.Players)
        {
            while (player.Hand.Count < handSize)
            {
                player.AddCardToHand(deck.Draw());
            }
        }

        return Task.CompletedTask;
    }
}