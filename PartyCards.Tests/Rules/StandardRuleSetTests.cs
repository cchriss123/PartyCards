using PartyCards.Models;
using PartyCards.Startup;

namespace PartyCards.Tests.Rules;

public class StandardRuleSetTests
{
    [Theory]
    [InlineData(GameVariantId.ApplesToApples, 1)]
    [InlineData(GameVariantId.TwoForOneApples, 2)]
    public async Task RoundAwardsAllGreenCardsToOnePlayer(
        GameVariantId variant, int greenCardCount)
    {
        var ruleSet = RuleSetFactory.Create(variant);
        var players = GameLobby.CreateBots(4);
        var greenCards = Enumerable.Range(1, greenCardCount)
            .Select(i => new Card($"Green {i}", CardType.Green))
            .ToArray();

        // Four hands of seven plus one replacement per non-judge.
        var redCards = Enumerable.Range(1, 31)
            .Select(i => new Card($"Red {i}", CardType.Red));

        var decks = new Dictionary<CardType, Deck>
        {
            [CardType.Green] = new Deck(greenCards),
            [CardType.Red] = new Deck(redCards)
        };

        var state = new GameState(players, decks);
        await ruleSet.SetupAsync(state);
        var judge = state.Judge;

        foreach (var phase in ruleSet.Phases)
        {
            await phase.ExecuteAsync(state);
        }

        var winner = Assert.Single(players, player => player.AwardedCards.Count > 0);
        Assert.NotSame(judge, winner);
        Assert.Equal(greenCardCount, ruleSet.GetScore(winner));
        Assert.All(greenCards, card => Assert.Contains(card, winner.AwardedCards));
        Assert.Equal(0, decks[CardType.Green].Count);
        Assert.Equal(0, decks[CardType.Red].Count);
        Assert.All(players, player => Assert.Equal(7, player.Hand.Count));
    }
}
