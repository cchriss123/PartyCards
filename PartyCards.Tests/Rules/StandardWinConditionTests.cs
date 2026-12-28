using PartyCards.Engine;
using PartyCards.Loading;
using PartyCards.Models;
using PartyCards.Startup;

namespace PartyCards.Tests.Rules;

[Trait("Suite", "StandardRules")]
public class StandardWinConditionTests
{
    [Theory]
    [InlineData(4, 8)]
    [InlineData(5, 7)]
    [InlineData(6, 6)]
    [InlineData(7, 5)]
    [InlineData(8, 4)]
    [InlineData(9, 4)]
    [InlineData(10, 4)]
    public void Rules14And15_OnlyAnIndividualReachingTheTargetEndsTheGame(
        int playerCount, int target)
    {
        var rules = RuleSetFactory.Create(GameVariantId.ApplesToApples);
        var players = GameLobby.CreateBots(playerCount);
        var state = new GameState(players, new Dictionary<CardType, Deck>());

        // Everyone is one point short, even though their combined score exceeds the target.
        foreach (var player in players)
        {
            Assert.Equal(0, rules.GetScore(player));
            for (int i = 1; i < target; i++)
                player.AwardCard(new Card($"Point {i}", CardType.Green));

            Assert.Equal(target - 1, rules.GetScore(player));
        }

        Assert.False(rules.IsGameOver(state));

        var winner = players[^1];
        winner.AwardCard(new Card("Final point", CardType.Green));

        Assert.Equal(target, rules.GetScore(winner));
        Assert.True(rules.IsGameOver(state));
    }

    [Fact]
    public async Task Rules13To15_EngineRepeatsRoundsAndStopsWithOneWinner()
    {
        var rules = RuleSetFactory.Create(GameVariantId.ApplesToApples);
        var players = GameLobby.CreateBots(4);
        var decks = DeckFactory.Create(rules.RequiredCardTypes);
        var state = new GameState(players, decks);
        int greenCount = decks[CardType.Green].Count;

        await new GameEngine(rules, state).RunAsync();

        // With four players, at most 4 * 7 rounds can finish without a winner.
        Assert.InRange(state.RoundNumber, 8, 29);
        Assert.Single(players, player => rules.GetScore(player) == 8);
        Assert.All(players, player => Assert.InRange(rules.GetScore(player), 0, 8));
        Assert.Equal(state.RoundNumber, players.Sum(rules.GetScore));
        Assert.Equal(greenCount - state.RoundNumber, decks[CardType.Green].Count);

        var awarded = players.SelectMany(player => player.AwardedCards).ToArray();
        Assert.All(awarded, card => Assert.Equal(CardType.Green, card.Type));
        Assert.Equal(state.RoundNumber, awarded.Distinct().Count());
    }
}
