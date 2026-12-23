using PartyCards.Interactions;
using PartyCards.Models;
using PartyCards.Phases;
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

        var chrisLog = new InteractionLog();
        var alexLog = new InteractionLog();
        var judgeLog = new InteractionLog();

        var chris = new Player(0, "Chris", chrisLog.CreateInteraction());
        var alex = new Player(1, "Alex", alexLog.CreateInteraction());
        var judge = new Player(2, "Sam", judgeLog.CreateInteraction());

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
        Assert.Contains(shuffled, submission => submission.Card == firstRed);
        Assert.Contains(shuffled, submission => submission.Card == secondRed);

        await phases.OfType<SelectWinnerPhase>().Single().ExecuteAsync(state);

        var judgeSelection = Assert.Single(judgeLog.Selections);
        var cards = shuffled.Select(submission => submission.Card).ToArray();
        Assert.Equal(cards, judgeSelection.CardOptions);
        Assert.Same(green, Assert.Single(judgeSelection.ContextCards));
        Assert.Single(judgeLog.Statuses);

        // The judge always chooses index zero, regardless of the shuffle.
        var winner = shuffled[0];
        Assert.Same(green, Assert.Single(winner.Player.AwardedCards));
        Assert.Empty(shuffled[1].Player.AwardedCards);

        Assert.Equal(2, judgeLog.Notifications.Count);
        var announcement = judgeLog.Notifications[1];
        Assert.Contains(winner.Player.Name, announcement.Message);
        Assert.Same(winner.Card, Assert.Single(announcement.ContextCards));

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
            Assert.Same(winner.Card, Assert.Single(log.Notifications[1].ContextCards));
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

    private sealed class InteractionLog
    {
        public List<SelectionRequest> Selections { get; } = [];
        public List<GameNotification> Notifications { get; } = [];
        public List<string> Statuses { get; } = [];

        public PlayerInteraction CreateInteraction()
        {
            return new PlayerInteraction(
                SelectIndexAsync: request =>
                {
                    // The hand and active cards change as the round progresses.
                    Selections.Add(new SelectionRequest(
                        request.Prompt, [.. request.CardOptions], [.. request.ContextCards]));
                    return Task.FromResult(0);
                },
                EnterTextAsync: _ => throw new InvalidOperationException("Unexpected text request."),
                NotifyAsync: notification =>
                {
                    Notifications.Add(notification);
                    return Task.CompletedTask;
                },
                ShowGameResultAsync: _ => throw new InvalidOperationException("Unexpected final result."),
                SetStatusAsync: message =>
                {
                    Statuses.Add(message);
                    return Task.CompletedTask;
                });
        }
    }
}
