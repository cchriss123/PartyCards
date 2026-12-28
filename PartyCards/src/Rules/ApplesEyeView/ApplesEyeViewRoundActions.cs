using PartyCards.Models;
using PartyCards.PlayerInteractions;
using PartyCards.Rules.Standard;

namespace PartyCards.Rules.ApplesEyeView;

public static class ApplesEyeViewRoundActions
{
    public static async Task<CardSubmission> GetWinningSubmissionAsync(GameState state)
    {
        await ChoosePerspectiveAsync(state, "the judge");
        return await StandardRoundActions.GetWinningSubmissionAsync(state);
    }

    public static async Task<CardSubmission> GetWinnerByVoteAsync(GameState state)
    {
        await ChoosePerspectiveAsync(state, "everyone");
        return await StandardRoundActions.GetWinnerByVoteAsync(state);
    }

    private static async Task ChoosePerspectiveAsync(GameState state, string audience)
    {
        var playerToLeftIndex = state.JudgeIndex == 0
            ? state.Players.Count - 1
            : state.JudgeIndex - 1;

        var playerToLeft = state.Players[playerToLeftIndex];

        var request = new TextRequest(
            $"Choose a perspective for {audience}:",
            state.ActiveCards);

        var perspective = await playerToLeft.Controller.EnterTextAsync(request);

        var notification = new GameNotification(
            $"Perspective for {audience}: {perspective}.",
            []);

        var tasks = state.Players.Select(player =>
            player.Controller.NotifyAsync(notification));

        await Task.WhenAll(tasks);
    }
}