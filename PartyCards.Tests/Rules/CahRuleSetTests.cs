using PartyCards.Engine;
using PartyCards.Models;
using PartyCards.Phases;
using PartyCards.PlayerControllers;
using PartyCards.PlayerInteractions;
using PartyCards.Rules.CardsAgainstHumanity;
using PartyCards.Startup;

namespace PartyCards.Tests.Rules;

public class CahRuleSetTests
{
    [Theory]
    [InlineData("What is missing?", 1, "What is missing? Breakfast.")]
    [InlineData("I packed ______.", 1, "I packed Breakfast.")]
    [InlineData("______ and ______.", 2, "Breakfast and Tea.")]
    [InlineData("______ + ______ = ______.", 3, "Breakfast + Tea = Toast.")]
    public async Task RoundPreservesPickOrderAndAwardsTheOriginalPrompt(
        string text, int count, string expected)
    {
        var order = new[] { 2, 0, 1 }.Take(count).ToArray();
        var playerLog = new ControllerLog(order);
        var judgeLog = new ControllerLog([0]);
        var player = new Player(0, "Chris", playerLog);
        var judge = new Player(1, "Sam", judgeLog);
        var prompt = new Card(text, CardType.Black);
        var hand = new[]
        {
            new Card("Tea.", CardType.White),
            new Card("Toast.", CardType.White),
            new Card("Breakfast.", CardType.White)
        };

        foreach (var card in hand)
            player.AddCardToHand(card);

        var decks = new Dictionary<CardType, Deck>
        {
            [CardType.Black] = new Deck([prompt])
        };

        var state = new GameState([player, judge], decks) { JudgeIndex = 1 };
        var phases = new CahRuleSet().Phases;

        await phases.OfType<DrawCardsPhase>().Single().ExecuteAsync(state);
        var reveal = Assert.Single(judgeLog.Notifications);
        Assert.Same(prompt, Assert.Single(reveal.ContextCards));

        await phases.OfType<SubmitCardsPhase>().Single().ExecuteAsync(state);

        var request = Assert.Single(playerLog.Requests);
        Assert.Equal(count, request.SelectionCount);
        Assert.Same(prompt, Assert.Single(request.ContextCards));
        Assert.Empty(judgeLog.Requests);

        var submission = Assert.Single(state.Submissions);
        Assert.Same(player, submission.Player);
        Assert.Equal(order.Select(i => hand[i]).ToArray(), submission.Cards.ToArray());
        Assert.Equal(hand.Where((_, i) => !order.Contains(i)).ToArray(), player.Hand.ToArray());

        await phases.OfType<SelectWinnerPhase>().Single().ExecuteAsync(state);

        var choice = Assert.Single(judgeLog.Requests);
        Assert.Equal(1, choice.SelectionCount);
        Assert.Equal(expected, Assert.Single(choice.CardOptions).Text);
        Assert.Same(prompt, Assert.Single(player.AwardedCards));
        Assert.Empty(judge.AwardedCards);
        Assert.Empty(state.ActiveCards);
        Assert.Empty(state.Submissions);

        Assert.Equal(2, playerLog.Notifications.Count);
        Assert.Equal(expected, Assert.Single(playerLog.Notifications[0].ContextCards).Text);
        Assert.Equal(2, judgeLog.Notifications.Count);

        foreach (var log in new[] { playerLog, judgeLog })
        {
            var announcement = log.Notifications[1];
            Assert.Contains(player.Name, announcement.Message);
            Assert.Equal(expected, Assert.Single(announcement.ContextCards).Text);
        }
    }

    [Fact]
    public async Task JudgeChoosesByPositionEvenWhenAnswersAreIdentical()
    {
        var judgeLog = new ControllerLog([1]);
        var judge = new Player(0, "Sam", judgeLog);
        var firstLog = new ControllerLog([]);
        var secondLog = new ControllerLog([]);
        var first = new Player(1, "Alex", firstLog);
        var second = new Player(2, "Chris", secondLog);
        var state = new GameState([judge, first, second], new Dictionary<CardType, Deck>());
        state.ActiveCards.Add(new Card("______ and ______.", CardType.Black));

        foreach (var player in new[] { first, second })
        {
            state.Submissions.Add(new CardSubmission(player,
            [
                new Card("Tea.", CardType.White),
                new Card("Toast.", CardType.White)
            ]));
        }

        await new ShuffleSubmissionsPhase().ExecuteAsync(state);
        var expectedWinner = state.Submissions[1];

        var winner = await CahRoundActions.GetWinningSubmissionAsync(state);

        Assert.Same(expectedWinner, winner);
        var options = Assert.Single(judgeLog.Requests).CardOptions;
        Assert.Equal(2, options.Count);
        Assert.All(options, answer => Assert.Equal("Tea and Toast.", answer.Text));

        foreach (var log in new[] { firstLog, secondLog })
        {
            var reveal = Assert.Single(log.Notifications);
            Assert.Equal(options.Select(c => c.Text), reveal.ContextCards.Select(c => c.Text));
        }
    }

    [Fact]
    public async Task FourBotsCanFinishAGameWithThreeCardSubmissions()
    {
        var players = GameLobby.CreateBots(4);
        var decks = new Dictionary<CardType, Deck>
        {
            [CardType.Black] = new Deck(Enumerable.Range(1, 30)
                .Select(i => new Card($"Prompt {i}: ______ + ______ = ______.", CardType.Black))),
            [CardType.White] = new Deck(Enumerable.Range(1, 310)
                .Select(i => new Card($"Answer {i}.", CardType.White)))
        };

        var state = new GameState(players, decks);
        var rules = new CahRuleSet();

        await new GameEngine(rules, state).RunAsync();

        Assert.True(rules.IsGameOver(state));
        Assert.Equal(state.RoundNumber, players.Sum(rules.GetScore));
        Assert.Equal(8, players.Max(rules.GetScore));
        Assert.All(players, p => Assert.Equal(10, p.Hand.Count));
        Assert.Equal(310 - 40 - 9 * state.RoundNumber, decks[CardType.White].Count);
    }

    private sealed class ControllerLog(int[] indexes) : IPlayerController
    {
        public List<SelectionRequest> Requests { get; } = [];
        public List<GameNotification> Notifications { get; } = [];

        public Task<IReadOnlyList<int>> SelectIndexesAsync(SelectionRequest request)
        {
            Assert.Equal(request.SelectionCount, indexes.Length);
            Requests.Add(request with
            {
                CardOptions = [.. request.CardOptions],
                ContextCards = [.. request.ContextCards]
            });

            return Task.FromResult<IReadOnlyList<int>>(indexes);
        }

        public Task NotifyAsync(GameNotification notification)
        {
            Notifications.Add(notification);
            return Task.CompletedTask;
        }

        public Task SetStatusAsync(string message) => Task.CompletedTask;

        public Task<string> EnterTextAsync(TextRequest request) =>
            throw new InvalidOperationException("Unexpected text request.");

        public Task ShowGameInfoAsync(GameInfo info)
            => throw new InvalidOperationException("Unexpected game info.");

        public Task ShowGameResultAsync(GameResult result) =>
            throw new InvalidOperationException("Unexpected final result.");
    }
}
