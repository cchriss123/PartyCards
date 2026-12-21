using PartyCards.Models;

namespace PartyCards.Phases;

public sealed class SelectWinnerPhase(
    Func<GameState, Task<CardSubmission>> selectWinner,
    Func<GameState, CardSubmission, Task> announceWinnerAsync)
    : IGamePhase
{
    public async Task ExecuteAsync(GameState state)
    {
        var winner = await selectWinner(state);

        foreach (var activeCard in state.ActiveCards)
        {
            winner.Player.AwardCard(activeCard);
        }

        await announceWinnerAsync(state, winner);

        state.ActiveCards.Clear();
        state.Submissions.Clear();
    }
}