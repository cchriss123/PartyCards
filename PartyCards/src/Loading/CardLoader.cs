
using PartyCards.Models;

namespace PartyCards.Loading;

public static class CardLoader
{
    public static Deck Load(string filePath, CardType cardType)
    {
        var cards = File.ReadAllLines(filePath)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(line => new Card(line.Trim(), cardType));

        return new Deck(cards);
    }
}