using PartyCards.Models;
using PartyCards.PlayerInteractions;
using PartyCards.Rules.Standard;

namespace PartyCards.Rules.ApplesEyeView;

public static class ApplesEyeViewRoundActions
{
    public static async Task<CardSubmission> GetWinningSubmissionAsync(GameState state)
    {
        var playerToLeftIndex = state.JudgeIndex == 0
            ? state.Players.Count - 1
            : state.JudgeIndex - 1;

        var playerToLeft = state.Players[playerToLeftIndex];

        var request = new TextRequest(
            "Choose a perspective for the judge:",
            state.ActiveCards);

        var perspective = await playerToLeft.Controller.EnterTextAsync(request);

        var notification = new GameNotification(
            $"The judge must choose from the perspective of {perspective}.",
            []);

        var tasks = state.Players.Select(player =>
            player.Controller.NotifyAsync(notification));

        await Task.WhenAll(tasks);

        return await StandardRoundActions.GetWinningSubmissionAsync(state);
    }
}