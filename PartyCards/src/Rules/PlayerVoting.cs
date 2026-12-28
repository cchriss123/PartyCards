using PartyCards.Models;
using PartyCards.PlayerInteractions;

namespace PartyCards.Rules;

public static class PlayerVoting
{
    public static async Task<CardSubmission> SelectWinnerAsync(
        GameState state, IReadOnlyDictionary<CardSubmission, Card> answers)
    {
        var tasks = state.Players.Select(player => VoteAsync(player, state, answers));
        var votes = await Task.WhenAll(tasks);

        var counts = new Dictionary<CardSubmission, int>();
        foreach (var vote in votes)
        {
            counts[vote] = counts.GetValueOrDefault(vote) + 1;
        }

        int highest = counts.Values.Max();
        var leaders = state.Submissions
            .Where(submission => counts.GetValueOrDefault(submission) == highest)
            .ToArray();

        if (leaders.Length == 1)
            return leaders[0];

        return await BreakTieAsync(state, leaders, answers);
    }

    private static async Task<CardSubmission> VoteAsync(
        Player player, GameState state, IReadOnlyDictionary<CardSubmission, Card> answers)
    {
        // The index on this ballot refers to the filtered list of submissions.
        var options = state.Submissions
            .Where(submission => submission.Player != player)
            .ToArray();

        var request = new SelectionRequest(
            "Vote for your favourite submission",
            options.Select(option => answers[option]).ToArray(),
            state.ActiveCards);

        var indexes = await player.Controller.SelectIndexesAsync(request);
        await player.Controller.SetStatusAsync("Waiting for other players to vote...");

        return options[indexes.Single()];
    }

    private static async Task<CardSubmission> BreakTieAsync(
        GameState state, CardSubmission[] leaders, IReadOnlyDictionary<CardSubmission, Card> answers)
    {
        if (leaders.Any(leader => leader.Player == state.Judge))
        {
            var notice = new GameNotification(
                "The judge is in the tie. Choosing randomly among the tied submissions.", []);

            await Task.WhenAll(state.Players.Select(player => player.Controller.NotifyAsync(notice)));
            return leaders[Random.Shared.Next(leaders.Length)];
        }

        var others = state.Players.Where(player => player != state.Judge);
        await Task.WhenAll(others.Select(player =>
            player.Controller.SetStatusAsync("Waiting for the judge to break the tie...")));

        var request = new SelectionRequest(
            "You are the judge. Break the tie",
            leaders.Select(leader => answers[leader]).ToArray(),
            state.ActiveCards);

        var indexes = await state.Judge.Controller.SelectIndexesAsync(request);
        return leaders[indexes.Single()];
    }
}
