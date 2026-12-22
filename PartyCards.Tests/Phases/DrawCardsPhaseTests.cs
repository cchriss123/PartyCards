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
        var red = new Card("Slasher films", CardType.Red);

        var judgeNotifications = new List<GameNotification>();
        var playerNotifications = new List<GameNotification>();
        var contexts = new List<Card[]>();

        Task<int> ChooseFirst(SelectionRequest request)
        {
            contexts.Add([.. request.ContextCards]);
            return Task.FromResult(0);
        }

        var player = new Player(0, "Chris", new PlayerInteraction(
            ChooseFirst,
            _ => throw new InvalidOperationException(),
            notification =>
            {
                playerNotifications.Add(notification);
                return Task.CompletedTask;
            },
            _ => Task.CompletedTask));

        var judge = new Player(1, "Sam", new PlayerInteraction(
            ChooseFirst,
            _ => throw new InvalidOperationException(),
            notification =>
            {
                judgeNotifications.Add(notification);
                return Task.CompletedTask;
            },
            _ => Task.CompletedTask));

        player.AddCardToHand(red);

        var decks = new Dictionary<CardType, Deck>
        {
            [CardType.Green] = new Deck([green])
        };

        var state = new GameState([player, judge], decks)
        {
            JudgeIndex = 1
        };

        var phases = new StandardRuleSet().Phases;

        await phases.OfType<DrawCardsPhase>().Single().ExecuteAsync(state);

        var reveal = Assert.Single(judgeNotifications);

        Assert.Same(green, Assert.Single(reveal.ContextCards));
        Assert.Empty(playerNotifications);
        Assert.Empty(contexts);

        await phases.OfType<SubmitCardsPhase>().Single().ExecuteAsync(state);

        var waiting = Assert.Single(playerNotifications);
        Assert.Contains("Waiting for other players", waiting.Message);
        Assert.Empty(waiting.ContextCards);
        Assert.Single(judgeNotifications);

        await phases.OfType<ShuffleSubmissionsPhase>().Single().ExecuteAsync(state);
        await phases.OfType<SelectWinnerPhase>().Single().ExecuteAsync(state);

        Assert.Equal(2, contexts.Count);
        Assert.All(contexts, cards => Assert.Same(green, Assert.Single(cards)));
        Assert.Same(green, Assert.Single(player.AwardedCards));

        Assert.Equal(3, playerNotifications.Count);
        Assert.Equal(2, judgeNotifications.Count);

        var submissions = playerNotifications[1];

        Assert.Contains("Waiting for the judge", submissions.Message);
        Assert.Same(red, Assert.Single(submissions.ContextCards));

        var result = playerNotifications[2];

        Assert.Same(red, Assert.Single(result.ContextCards));
        Assert.Contains(player.Name, result.Message);
        Assert.Equal(result, judgeNotifications[1]);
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
}
