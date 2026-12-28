using PartyCards.Loading;
using PartyCards.Models;
using PartyCards.Startup;

namespace PartyCards.Tests.Loading;

[Trait("Suite", "StandardRules")]
public class CardLoaderTests
{
    [Theory]
    [InlineData("Green.txt", "Green", 614)]
    [InlineData("Red.txt", "Red", 1826)]
    public void Rules01And02_StandardDeckContainsEveryCardFromItsFile(
        string fileName, string type, int expectedCount)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Resources", "Cards", fileName);
        var expected = File.ReadAllLines(path)
            .Select(line => line.Trim())
            .Where(line => line.Length > 0);

        var rules = RuleSetFactory.Create(GameVariantId.ApplesToApples);
        var decks = DeckFactory.Create(rules.RequiredCardTypes);
        var cardType = new CardType(type);
        var deck = decks[cardType];

        Assert.Equal(expectedCount, deck.Count);

        var actual = new List<string>();
        while (deck.Count > 0)
        {
            var card = deck.Draw();
            Assert.Equal(cardType, card.Type);
            actual.Add(card.Text);
        }

        // Sorting ignores draw order but still checks repeated lines.
        Assert.Equal(expected.Order(StringComparer.Ordinal), actual.Order(StringComparer.Ordinal));
    }
}
