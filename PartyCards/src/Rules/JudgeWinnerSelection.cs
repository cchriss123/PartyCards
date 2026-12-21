using PartyCards.Models;
using SelectionRequest = PartyCards.Interactions.SelectionRequest;


namespace PartyCards.Rules;

public static class JudgeWinnerSelection
{
    public static async Task<CardSubmission> SelectAsync(GameState state)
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