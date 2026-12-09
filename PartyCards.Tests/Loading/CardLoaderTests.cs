using PartyCards.Loading;
using PartyCards.Models;

namespace PartyCards.Tests.Loading;

public class CardLoaderTests
{
    [Theory]
    [InlineData("redApples.txt", "Red", 1826)]
    [InlineData("greenApples.txt", "Green", 614)]
    public void Load_LoadsAllCards(
        string fileName, string type, int expectedCount)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Resources", "Cards", fileName);

        var deck = CardLoader.Load(path, new CardType(type));

        Assert.Equal(expectedCount, deck.Count);
    }
}