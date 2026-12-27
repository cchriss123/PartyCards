using PartyCards.Models;
using PartyCards.Phases;
using PartyCards.PlayerControllers;
using PartyCards.PlayerInteractions;
using PartyCards.Rules.Standard;

namespace PartyCards.Tests.Phases;

public class DrawCardsPhaseTests
{
    [Fact]
    public async Task Rule06And08_PlayersReceiveCorrectCardsAndNotifications()
    {
        var green = new Card("Dangerous", CardType.Green);
        var firstRed = new Card("Slasher films", CardType.Red);
        var secondRed = new Card("Fire", CardType.Red);

        var chrisLog = new ControllerLog();
        var alexLog = new ControllerLog();
        var judgeLog = new ControllerLog();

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

        // The judge always chooses index zero, regardless of the shuffle.
        var winner = shuffled[0];
        var winningCard = Assert.Single(winner.Cards);

        Assert.Same(green, Assert.Single(winner.Player.AwardedCards));
        Assert.Empty(shuffled[1].Player.AwardedCards);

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

            return Task.FromResult<IReadOnlyList<int>>([0]);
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