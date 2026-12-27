using PartyCards.Models;
using PartyCards.Phases;

namespace PartyCards.Rules;

public interface IRuleSet
{
    IReadOnlyList<IGamePhase> Phases { get; }

    Task SetupAsync(GameState state);
    bool IsGameOver(GameState state);
    int GetScore(Player player);
    IReadOnlyList<CardType> RequiredCardTypes { get; }
    
}
