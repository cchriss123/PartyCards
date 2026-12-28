using System.Text;
using PartyCards.Models;
using PartyCards.PlayerInteractions;
using PartyCards.Rules.Standard;

namespace PartyCards.Rules.CardsAgainstHumanity;

public static class CahRoundActions
{
    private const string Blank = "______";

    public static async Task<CardSubmission> SelectCardsAsync(
        Player player, GameState state)
    {
        var prompt = state.ActiveCards.Single();

        // Questions without blanks still require one white card.
        int count = Math.Max(1, prompt.Text.Split(Blank).Length - 1);

        var request = new SelectionRequest(
            count == 1
                ? "Choose one white card"
                : $"Choose {count} white cards in the order they should be read",
            player.Hand,
            state.ActiveCards,
            count);

        var indexes = await player.Controller.SelectIndexesAsync(request);
        var cards = indexes.Select(index => player.Hand[index]).ToArray();

        await player.Controller.SetStatusAsync("Waiting for other players to submit...");

        return new CardSubmission(player, cards);
    }
    
    public static Task<CardSubmission> GetWinningSubmissionAsync(GameState state)
    {
        var prompt = state.ActiveCards.Single();

        var answers = state.Submissions
            .Select(submission => FormatAnswer(prompt, submission.Cards))
            .ToArray();

        var request = new SelectionRequest(
            "Choose the funniest answer",
            answers,
            state.ActiveCards);

        return StandardRoundActions.AskJudgeAsync(state, request);
    }

    public static Task<CardSubmission> GetWinnerByVoteAsync(GameState state)
    {
        var prompt = state.ActiveCards.Single();
        var answers = state.Submissions.ToDictionary(
            submission => submission,
            submission => FormatAnswer(prompt, submission.Cards));

        return PlayerVoting.SelectWinnerAsync(state, answers);
    }

    public static Task AnnounceWinnerAsync(GameState state, CardSubmission winner)
    {
        var answer = FormatAnswer(state.ActiveCards.Single(), winner.Cards);

        var notification = new GameNotification(
            $"Round {state.RoundNumber + 1} - {winner.Player.Name} won with:",
            [answer]);

        return Task.WhenAll(state.Players.Select(player =>
            player.Controller.NotifyAsync(notification)));
    }

    private static Card FormatAnswer(Card prompt, IReadOnlyList<Card> cards)
    {
        var parts = prompt.Text.Split(Blank);

        if (parts.Length == 1)
            return new Card($"{prompt.Text} {cards.Single().Text}", CardType.Black);

        var answer = new StringBuilder(parts[0]);

        for (int i = 0; i < cards.Count; i++)
        {
            answer.Append(cards[i].Text.TrimEnd('.'));
            answer.Append(parts[i + 1]);
        }

        return new Card(answer.ToString(), CardType.Black);
    }
}
