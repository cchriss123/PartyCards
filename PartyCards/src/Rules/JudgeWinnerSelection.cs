using PartyCards.Models;

namespace PartyCards.Rules;

public static class JudgeWinnerSelection
{
    public static async Task<CardSubmission> SelectAsync(GameState state)
    {
        var cards = state.Submissions
            .Select(submission => submission.Card)
            .ToArray();

        var index = await state.Judge.Controller.ChooseWinnerIndexAsync(
            cards, state.ActiveCards);

        return state.Submissions[index];
    }
}