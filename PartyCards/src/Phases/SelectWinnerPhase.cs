using PartyCards.Models;

namespace PartyCards.Phases;

public sealed class SelectWinnerPhase(Func<GameState, Task<CardSubmission>> selectWinner) : IGamePhase
{
    public async Task ExecuteAsync(GameState state)
    {
        var winningSubmission = await selectWinner(state);

        foreach (var activeCard in state.ActiveCards)
        {
            winningSubmission.Player.AwardCard(activeCard);
        }

        state.ActiveCards.Clear();
        state.Submissions.Clear();
    }
}