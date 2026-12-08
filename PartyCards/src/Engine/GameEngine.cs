using PartyCards.Models;
using PartyCards.Rules;

namespace PartyCards.Engine;

public sealed class GameEngine(IRuleSet ruleSet, GameState state)
{
    public async Task RunAsync()
    {
        await ruleSet.SetupAsync(state);
        
        while (!ruleSet.IsGameOver(state))
        {
            foreach (var phase in ruleSet.Phases)
            {
                await phase.ExecuteAsync(state);
            }

            state.RoundNumber++;
        }
    }
}