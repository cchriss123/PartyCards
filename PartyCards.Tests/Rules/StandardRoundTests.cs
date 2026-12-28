using PartyCards.Models;
using PartyCards.Phases;
using PartyCards.Startup;

namespace PartyCards.Tests.Rules;

[Trait("Suite", "StandardRules")]
public class StandardRoundTests
{
    [Fact]
    public async Task Rule08_SubmissionsAreShuffledBeforeJudgingWithoutChangingOwnership()
    {
        var rules = RuleSetFactory.Create(GameVariantId.ApplesToApples);
        var phases = rules.Phases.ToList();
        var submit = phases.OfType<SubmitCardsPhase>().Single();
        var shuffle = phases.OfType<ShuffleSubmissionsPhase>().Single();
        var judge = phases.OfType<SelectWinnerPhase>().Single();

        Assert.True(phases.IndexOf(submit) < phases.IndexOf(shuffle));
        Assert.True(phases.IndexOf(shuffle) < phases.IndexOf(judge));

        var players = GameLobby.CreateBots(4);
        var state = new GameState(players, new Dictionary<CardType, Deck>());
        var entries = players.Skip(1)
            .Select(player => new CardSubmission(player, [new Card(player.Name, CardType.Red)]))
            .ToArray();

        var firstPlayers = new HashSet<Player>();
        for (int i = 0; i < 64; i++)
        {
            state.Submissions.Clear();
            state.Submissions.AddRange(entries);
            await shuffle.ExecuteAsync(state);

            Assert.Equal(entries.Length, state.Submissions.Count);
            Assert.All(entries, entry => Assert.Contains(entry, state.Submissions));
            firstPlayers.Add(state.Submissions[0].Player);
        }

        Assert.True(firstPlayers.Count > 1, "The same submission was always first.");
    }

    [Fact]
    public async Task Rules11And12_PlayedCardsLeaveTheGameAndOnlyMissingCardsAreReplaced()
    {
        var rules = RuleSetFactory.Create(GameVariantId.ApplesToApples);
        var players = GameLobby.CreateBots(4);
        var green = new Card("Bright", CardType.Green);
        var decks = new Dictionary<CardType, Deck>
        {
            [CardType.Green] = new Deck([green]),
            [CardType.Red] = new Deck(Enumerable.Range(1, 31)
                .Select(i => new Card($"Red {i}", CardType.Red)))
        };

        var state = new GameState(players, decks);
        await rules.SetupAsync(state);
        var judge = state.Judge;
        var hands = players.ToDictionary(player => player, player => player.Hand.ToArray());

        foreach (var phase in rules.Phases)
            await phase.ExecuteAsync(state);

        Assert.Empty(state.Submissions);
        Assert.Empty(state.ActiveCards);
        Assert.Equal(hands[judge], judge.Hand);
        var allHands = players.SelectMany(player => player.Hand).ToArray();
        Assert.Equal(28, allHands.Distinct().Count());

        foreach (var player in players.Where(player => player != judge))
        {
            // Bots submit their first card. Each keeps the other six and draws one.
            Assert.DoesNotContain(hands[player][0], allHands);
            Assert.All(hands[player].Skip(1), card => Assert.Contains(card, player.Hand));
            Assert.Equal(7, player.Hand.Count);
            Assert.All(player.Hand, card => Assert.Equal(CardType.Red, card.Type));
        }

        Assert.Equal(0, decks[CardType.Red].Count);
        Assert.Throws<InvalidOperationException>(() => decks[CardType.Red].Draw());
    }

    [Fact]
    public async Task Rule13_JudgeMovesToTheNextPlayerAndWrapsAround()
    {
        var players = GameLobby.CreateBots(4);
        var state = new GameState(players, new Dictionary<CardType, Deck>()) { JudgeIndex = 0 };
        var rules = RuleSetFactory.Create(GameVariantId.ApplesToApples);
        var rotate = rules.Phases.OfType<RotateJudgePhase>().Single();

        foreach (var expected in new[] { players[1], players[2], players[3], players[0] })
        {
            await rotate.ExecuteAsync(state);
            Assert.Same(expected, state.Judge);
        }
    }
}
