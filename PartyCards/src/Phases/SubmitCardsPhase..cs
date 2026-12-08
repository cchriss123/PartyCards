using PartyCards.Models;

namespace PartyCards.Phases;

public sealed class SubmitCardsPhase(
    Func<Player, GameState, bool> canSubmit) : IGamePhase
{
    public async Task ExecuteAsync(GameState state)
    {
        state.Submissions.Clear();

        var tasks = state.Players
            .Where(player => canSubmit(player, state))
            .Select(player => SelectCardAsync(player, state));

        var submissions = await Task.WhenAll(tasks);

        foreach (var submission in submissions)
        {
            submission.Player.RemoveCardFromHand(submission.Card);
            state.Submissions.Add(submission);
        }
    }

    private static async Task<CardSubmission> SelectCardAsync(
        Player player, GameState state)
    {
        var index = await player.Controller.ChooseCardIndexAsync(
            player.Hand, state.ActiveCards);

        return new CardSubmission(player, player.Hand[index]);
    }
}