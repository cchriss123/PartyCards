using PartyCards.Models;
using PartyCards.Startup;

namespace PartyCards.Tests.Rules;

[Trait("Suite", "StandardRules")]
public class StandardSetupTests
{
    [Fact]
    public async Task Rule03_BothDecksVaryAcrossIdenticalSetups()
    {
        var rules = RuleSetFactory.Create(GameVariantId.ApplesToApples);
        var green = CreateCards(CardType.Green, 20);
        var red = CreateCards(CardType.Red, 48);
        var firstGreenCards = new HashSet<Card>();
        var firstRedCards = new HashSet<Card>();

        // A valid shuffle can leave the order unchanged on any one attempt.
        for (int i = 0; i < 64; i++)
        {
            var state = CreateState(green, red);
            await rules.SetupAsync(state);

            firstGreenCards.Add(state.Decks[CardType.Green].Draw());
            firstRedCards.Add(state.Players[0].Hand[0]);
        }

        Assert.True(firstGreenCards.Count > 1, "The same green card was always on top.");
        Assert.True(firstRedCards.Count > 1, "The same red card was always dealt first.");
    }

    [Fact]
    public async Task Rule04_EveryoneIncludingTheJudgeReceivesSevenRedCards()
    {
        var green = CreateCards(CardType.Green, 10);
        var red = CreateCards(CardType.Red, 28);
        var state = CreateState(green, red);
        var rules = RuleSetFactory.Create(GameVariantId.ApplesToApples);

        await rules.SetupAsync(state);

        Assert.All(state.Players, player =>
        {
            Assert.Equal(7, player.Hand.Count);
            Assert.All(player.Hand, card => Assert.Equal(CardType.Red, card.Type));
        });

        Assert.Equal(0, state.Decks[CardType.Red].Count);
        Assert.True(red.ToHashSet().SetEquals(state.Players.SelectMany(player => player.Hand)));

        var remaining = state.Decks[CardType.Green];
        Assert.Equal(green.Length, remaining.Count);
        var drawn = new List<Card>();
        while (remaining.Count > 0)
            drawn.Add(remaining.Draw());

        Assert.True(green.ToHashSet().SetEquals(drawn));
    }

    [Fact]
    public async Task Rule05_StartingJudgeIsAValidPlayerAndVariesBetweenGames()
    {
        var rules = RuleSetFactory.Create(GameVariantId.ApplesToApples);
        var red = CreateCards(CardType.Red, 28);
        var judges = new HashSet<int>();

        for (int i = 0; i < 64; i++)
        {
            var state = CreateState([], red);
            await rules.SetupAsync(state);

            Assert.InRange(state.JudgeIndex, 0, state.Players.Count - 1);
            judges.Add(state.JudgeIndex);
        }

        Assert.True(judges.Count > 1, "The same player always started as judge.");
    }

    private static GameState CreateState(Card[] green, Card[] red)
    {
        var decks = new Dictionary<CardType, Deck>
        {
            [CardType.Green] = new Deck(green),
            [CardType.Red] = new Deck(red)
        };

        return new GameState(GameLobby.CreateBots(4), decks);
    }

    private static Card[] CreateCards(CardType type, int count)
    {
        return Enumerable.Range(1, count).Select(i => new Card($"{type.Name} {i}", type)).ToArray();
    }
}
