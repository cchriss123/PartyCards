using PartyCards.Models;

namespace PartyCards.Loading;

public static class StandardDeckLoader
{
    public static IReadOnlyDictionary<CardType, Deck> Load()
    {
        var cardsPath = Path.Combine(
            AppContext.BaseDirectory, "Resources", "Cards");

        return new Dictionary<CardType, Deck>
        {
            [CardType.Red] = CardLoader.Load(
                Path.Combine(cardsPath, "redApples.txt"), CardType.Red),

            [CardType.Green] = CardLoader.Load(
                Path.Combine(cardsPath, "greenApples.txt"), CardType.Green)
        };
    }
}