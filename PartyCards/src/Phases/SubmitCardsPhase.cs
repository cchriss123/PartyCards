using PartyCards.Models;

namespace PartyCards.Phases;

public sealed class SubmitCardsPhase(
    Func<Player, GameState, bool> canSubmit,
    Func<Player, GameState, Task<CardSubmission>> selectCardAsync)
    : IGamePhase
{
    public async Task ExecuteAsync(GameState state)
    {
        state.Submissions.Clear();

        var tasks = state.Players
            .Where(player => canSubmit(player, state))
            .Select(player => selectCardAsync(player, state));

        var submissions = await Task.WhenAll(tasks);

        foreach (var submission in submissions)
        {
            submission.Player.RemoveCardsFromHand(submission.Cards);
            state.Submissions.Add(submission);
        }
    }
}