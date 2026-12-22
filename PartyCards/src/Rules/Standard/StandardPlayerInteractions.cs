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

    public static async Task<CardSubmission> SelectCardAsync(Player player, GameState state)
    {
        var request = new SelectionRequest(
            "Choose a card to play",
            player.Hand,
            state.ActiveCards);

        var index = await player.Interaction.SelectIndexAsync(request);

        await player.Interaction.NotifyAsync(new GameNotification(
            "Card selected. Waiting for other players to submit...", []));

        return new CardSubmission(player, player.Hand[index]);
    }

    public static async Task<CardSubmission> SelectWinnerAsync(GameState state)
    {
        var cards = state.Submissions
            .Select(submission => submission.Card)
            .ToArray();

        var notification = new GameNotification(
            "All cards are in. Waiting for the judge to select a winner...", cards);

        var tasks = state.Players
            .Where(player => player != state.Judge)
            .Select(player => player.Interaction.NotifyAsync(notification));

        await Task.WhenAll(tasks);

        var request = new SelectionRequest(
            "Choose the winning card",
            cards,
            state.ActiveCards);

        var index = await state.Judge.Interaction.SelectIndexAsync(request);

        return state.Submissions[index];
    }

    public static Task AnnounceWinnerAsync(GameState state, CardSubmission winner)
    {
        var notification = new GameNotification(
            $"Round {state.RoundNumber + 1} - {winner.Player.Name} won with:",
            [winner.Card]);

        return Task.WhenAll(state.Players.Select(player =>
            player.Interaction.NotifyAsync(notification)));
    }
}
