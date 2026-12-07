using System.Runtime.InteropServices;
using PartyCards.Models;

namespace PartyCards.Phases;

public sealed class ShuffleSubmissionsPhase : IGamePhase
{
    public Task ExecuteAsync(GameState state)
    {
        Random.Shared.Shuffle(CollectionsMarshal.AsSpan(state.Submissions));

        return Task.CompletedTask;
    }
}