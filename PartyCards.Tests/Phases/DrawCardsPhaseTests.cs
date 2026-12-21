using PartyCards.Interactions;
using PartyCards.Models;
using PartyCards.Phases;
using PartyCards.Rules;

namespace PartyCards.Tests.Phases;

public class DrawCardsPhaseTests
{
    [Fact]
    public async Task Rule06_JudgeGetsAnEarlyRevealAndEveryoneGetsContextWhenChoosing()
    {
        var green = new Card("Dangerous", CardType.Green);
        var red = new Card("Slasher films", CardType.Red);
        var judgeNotifications = new List<GameNotification>();
        var requests = new List<SelectionRequest>();

        Task<int> ChooseFirst(SelectionRequest request)
        {
            requests.Add(request);
            return Task.FromResult(0);
        }

        var player = new Player(0, "Chris", new PlayerInteraction(
            ChooseFirst,
            _ => throw new InvalidOperationException(),
            _ => throw new InvalidOperationException("The non-judge already gets the card when choosing.")));
        var judge = new Player(1, "Sam", new PlayerInteraction(
            ChooseFirst,
            _ => throw new InvalidOperationException(),
            notification =>
            {
                judgeNotifications.Add(notification);
                return Task.CompletedTask;
            }));

        player.AddCardToHand(red);
        var decks = new Dictionary<CardType, Deck> { [CardType.Green] = new Deck([green]) };
        var state = new GameState([player, judge], decks) { JudgeIndex = 1 };

        await new DrawCardsPhase(CardType.Green, 1).ExecuteAsync(state);

        var reveal = Assert.Single(judgeNotifications);
        Assert.Same(green, Assert.Single(reveal.ContextCards));
        Assert.Empty(requests);

        await new SubmitCardsPhase((p, game) => p != game.Judge).ExecuteAsync(state);
        var winner = await JudgeWinnerSelection.SelectAsync(state);

        Assert.Same(player, winner.Player);
        Assert.Equal(2, requests.Count);
        Assert.All(requests, request => Assert.Same(green, Assert.Single(request.ContextCards)));
        Assert.Single(judgeNotifications);
    }
}
