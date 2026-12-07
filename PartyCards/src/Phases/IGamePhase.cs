
using PartyCards.Models;
namespace PartyCards.Phases;

public interface IGamePhase
{
    Task ExecuteAsync(GameState state);
}