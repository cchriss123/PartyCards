using PartyCards.Models;

namespace PartyCards.Loading;

public static class DeckFactory
{
    public static IReadOnlyDictionary<CardType, Deck> Create(
        IReadOnlyList<CardType> cardTypes)
    {
        var cardsPath = Path.Combine(
            AppContext.BaseDirectory, "Resources", "Cards");

        return cardTypes.ToDictionary(
            type => type,
            type => CardLoader.Load(
                Path.Combine(cardsPath, $"{type.Name}.txt"), type));
    }
}