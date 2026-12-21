using PartyCards.Interactions;
using PartyCards.Models;

namespace PartyCards.Rules.Standard;

public static class StandardPlayerInteractions
{
    public static Task NotifyJudgeAsync(GameState state)
    {
        var notification = new GameNotification(
            "You are the judge. Waiting for submissions...",
            [.. state.ActiveCards]);

        return state.Judge.Interaction.NotifyAsync(notification);
    }

    public static async Task<CardSubmission> SelectCardAsync(
        Player player, GameState state)
    {
        var request = new SelectionRequest(
            "Choose a card to play",
            player.Hand,
            state.ActiveCards);

        var index = await player.Interaction.SelectIndexAsync(request);

        return new CardSubmission(player, player.Hand[index]);
    }

    public static async Task<CardSubmission> SelectWinnerAsync(GameState state)
    {
        var cards = state.Submissions
            .Select(submission => submission.Card)
            .ToArray();

        var request = new SelectionRequest(
            "Choose the winning card",
            cards,
            state.ActiveCards);

        var index = await state.Judge.Interaction.SelectIndexAsync(request);

        return state.Submissions[index];
    }
}