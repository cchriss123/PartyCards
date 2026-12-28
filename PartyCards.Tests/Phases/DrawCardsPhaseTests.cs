using PartyCards.Models;
using PartyCards.Phases;
using PartyCards.PlayerControllers;
using PartyCards.PlayerInteractions;
using PartyCards.Rules.Standard;
using PartyCards.Startup;

namespace PartyCards.Tests.Phases;

public class DrawCardsPhaseTests
{
    [Theory]
    [Trait("Suite", "StandardRules")]
    [InlineData(0)]
    [InlineData(1)]
    public async Task Rules06And08And10_EveryoneSeesTheSameCardsAndTheJudgesChoiceWins(int choice)
    {
        var green = new Card("Dangerous", CardType.Green);
        var firstRed = new Card("Slasher films", CardType.Red);
        var secondRed = new Card("Fire", CardType.Red);

        var chrisLog = new ControllerLog();
        var alexLog = new ControllerLog();
        var judgeLog = new ControllerLog { Choice = choice };

        var chris = new Player(0, "Chris", chrisLog);
        var alex = new Player(1, "Alex", alexLog);
        var judge = new Player(2, "Sam", judgeLog);

        chris.AddCardToHand(firstRed);
        alex.AddCardToHand(secondRed);

        var decks = new Dictionary<CardType, Deck>
        {
            [CardType.Green] = new Deck([green])
        };

        var state = new GameState([chris, alex, judge], decks) { JudgeIndex = 2 };
        var phases = new StandardRuleSet().Phases;

        // The judge sees the green card before anyone submits.
        await phases.OfType<DrawCardsPhase>().Single().ExecuteAsync(state);

        var reveal = Assert.Single(judgeLog.Notifications);
        Assert.Same(green, Assert.Single(reveal.ContextCards));
        Assert.Contains("Waiting for players to submit", Assert.Single(judgeLog.Statuses));
        Assert.Empty(judgeLog.Selections);

        var playerLogs = new[] { chrisLog, alexLog };

        foreach (var log in playerLogs)
        {
            Assert.Empty(log.Selections);
            Assert.Empty(log.Notifications);
            Assert.Empty(log.Statuses);
        }

        await phases.OfType<SubmitCardsPhase>().Single().ExecuteAsync(state);

        Assert.Empty(judgeLog.Selections);
        Assert.Same(firstRed, Assert.Single(Assert.Single(chrisLog.Selections).CardOptions));
        Assert.Same(secondRed, Assert.Single(Assert.Single(alexLog.Selections).CardOptions));

        // Submitted cards are removed from the players' hands.
        Assert.Empty(chris.Hand);
        Assert.Empty(alex.Hand);

        foreach (var log in playerLogs)
        {
            var selection = Assert.Single(log.Selections);
            Assert.Same(green, Assert.Single(selection.ContextCards));
            Assert.Contains("Waiting for other players", Assert.Single(log.Statuses));
            Assert.Empty(log.Notifications);
        }

        await phases.OfType<ShuffleSubmissionsPhase>().Single().ExecuteAsync(state);

        // Capture the order before the winner phase clears the submissions.
        var shuffled = state.Submissions.ToArray();

        Assert.Equal(2, shuffled.Length);

        var chrisSubmission = Assert.Single(shuffled, submission => submission.Player == chris);
        var alexSubmission = Assert.Single(shuffled, submission => submission.Player == alex);

        Assert.Same(firstRed, Assert.Single(chrisSubmission.Cards));
        Assert.Same(secondRed, Assert.Single(alexSubmission.Cards));

        await phases.OfType<SelectWinnerPhase>().Single().ExecuteAsync(state);

        var judgeSelection = Assert.Single(judgeLog.Selections);

        var cards = shuffled
            .Select(submission => submission.Cards.Single())
            .ToArray();

        Assert.Equal(cards, judgeSelection.CardOptions);
        Assert.Same(green, Assert.Single(judgeSelection.ContextCards));
        Assert.Single(judgeLog.Statuses);

        // Resolve the judge's index against the actual shuffled order.
        var winner = shuffled[choice];
        var winningCard = Assert.Single(winner.Cards);

        Assert.Same(green, Assert.Single(winner.Player.AwardedCards));
        Assert.All(state.Players.Where(player => player != winner.Player),
            player => Assert.Empty(player.AwardedCards));

        Assert.Equal(2, judgeLog.Notifications.Count);

        var announcement = judgeLog.Notifications[1];

        Assert.Contains(winner.Player.Name, announcement.Message);
        Assert.Same(winningCard, Assert.Single(announcement.ContextCards));

        foreach (var log in playerLogs)
        {
            Assert.Single(log.Selections);
            Assert.Equal(2, log.Statuses.Count);
            Assert.Contains("Waiting for the judge", log.Statuses[1]);

            Assert.Equal(2, log.Notifications.Count);

            var submissions = log.Notifications[0];

            Assert.Equal(cards, submissions.ContextCards);
            Assert.DoesNotContain("Waiting", submissions.Message);
            Assert.Equal(announcement.Message, log.Notifications[1].Message);
            Assert.Same(winningCard, Assert.Single(log.Notifications[1].ContextCards));
        }
    }

    [Fact]
    [Trait("Suite", "StandardRules")]
    public async Task Rules07And09_NobodySeesSubmissionsUntilTheLastPlayerHasChosen()
    {
        var pending = new TaskCompletionSource<IReadOnlyList<int>>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var slow = new ControllerLog { PendingChoice = pending.Task };
        var fast = new ControllerLog { Choice = 1 };
        var other = new ControllerLog { Choice = 1 };
        var judge = new ControllerLog();
        var players = new[]
        {
            new Player(0, "Chris", slow),
            new Player(1, "Alex", fast),
            new Player(2, "Sam", other),
            new Player(3, "Kim", judge)
        };

        var green = new Card("Funny", CardType.Green);
        var decks = new Dictionary<CardType, Deck>
        {
            [CardType.Green] = new Deck([green]),
            [CardType.Red] = new Deck(Enumerable.Range(1, 31)
                .Select(i => new Card($"Red {i}", CardType.Red)))
        };

        var state = new GameState(players, decks);
        var rules = RuleSetFactory.Create(GameVariantId.ApplesToApples);
        await rules.SetupAsync(state);
        state.JudgeIndex = 3;
        var chosen = players.Take(3).Select(player => player.Hand[1]).ToArray();

        // The first player is still thinking. Both later players can already answer.
        var round = PlayRoundAsync(state, rules.Phases);

        Assert.False(round.IsCompleted);
        var submitters = new[] { slow, fast, other };
        for (int i = 0; i < submitters.Length; i++)
        {
            var request = Assert.Single(submitters[i].Selections);
            Assert.Equal(players[i].Hand, request.CardOptions);
            Assert.Same(green, Assert.Single(request.ContextCards));
            Assert.Empty(submitters[i].Notifications);
        }

        Assert.Empty(judge.Selections);
        Assert.Same(green, Assert.Single(Assert.Single(judge.Notifications).ContextCards));
        Assert.All(players, player => Assert.Empty(player.AwardedCards));

        pending.SetResult([1]);
        await round.WaitAsync(TimeSpan.FromSeconds(5));

        var options = Assert.Single(judge.Selections).CardOptions;
        Assert.Equal(3, options.Count);
        Assert.All(chosen, card => Assert.Contains(card, options));
        foreach (var log in submitters)
        {
            Assert.Single(log.Selections);
            Assert.Equal(options, log.Notifications[0].ContextCards);
        }
    }

    private static async Task PlayRoundAsync(GameState state, IReadOnlyList<IGamePhase> phases)
    {
        foreach (var phase in phases)
            await phase.ExecuteAsync(state);
    }

    [Fact]
    public async Task DrawWithoutCallback_DoesNotRequireAJudge()
    {
        var green = new Card("Dangerous", CardType.Green);

        var decks = new Dictionary<CardType, Deck>
        {
            [CardType.Green] = new Deck([green])
        };

        var state = new GameState([], decks);

        await new DrawCardsPhase(CardType.Green, 1).ExecuteAsync(state);

        Assert.Same(green, Assert.Single(state.ActiveCards));
    }

    private sealed class ControllerLog : IPlayerController
    {
        public int Choice { get; init; }
        public Task<IReadOnlyList<int>>? PendingChoice { get; init; }
        public List<SelectionRequest> Selections { get; } = [];
        public List<GameNotification> Notifications { get; } = [];
        public List<string> Statuses { get; } = [];

        public Task<IReadOnlyList<int>> SelectIndexesAsync(SelectionRequest request)
        {
            // The hand and active cards change as the round progresses.
            Selections.Add(request with
            {
                CardOptions = [.. request.CardOptions],
                ContextCards = [.. request.ContextCards]
            });

            Assert.Equal(1, request.SelectionCount);

            return PendingChoice ?? Task.FromResult<IReadOnlyList<int>>([Choice]);
        }

        public Task<string> EnterTextAsync(TextRequest request)
            => throw new InvalidOperationException("Unexpected text request.");

        public Task NotifyAsync(GameNotification notification)
        {
            Notifications.Add(notification);
            return Task.CompletedTask;
        }

        public Task ShowGameInfoAsync(GameInfo info)
            => throw new InvalidOperationException("Unexpected game info.");

        public Task ShowGameResultAsync(GameResult result)
            => throw new InvalidOperationException("Unexpected final result.");

        public Task SetStatusAsync(string message)
        {
            Statuses.Add(message);
            return Task.CompletedTask;
        }
    }
}