using PartyCards.Phases;
using PartyCards.Models;

namespace PartyCards.Rules;

public interface IRuleSet
{
    IReadOnlyList<IGamePhase> Phases { get; }
    bool IsGameOver(GameState state);
    Task SetupAsync(GameState state);
    int GetScore(Player player);


}