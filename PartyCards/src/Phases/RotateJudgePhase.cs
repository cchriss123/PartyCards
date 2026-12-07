using PartyCards.Models;

namespace PartyCards.Phases;

public sealed class RotateJudgePhase : IGamePhase
{
    public Task ExecuteAsync(GameState state)
    {
        state.JudgeIndex++;

        if (state.JudgeIndex >= state.Players.Count)
        {
            state.JudgeIndex = 0;
        }

        return Task.CompletedTask;
    }
}