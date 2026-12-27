using PartyCards.Models;
namespace PartyCards.Rules.Standard;


public static class StandardWinCondition
{
    public static bool IsGameOver(
        GameState state, Func<Player, int> getScore)
    {
        var requiredScore = state.Players.Count switch
        {
            4 => 8,
            5 => 7,
            6 => 6,
            7 => 5,
            >= 8 => 4,
            _ => throw new InvalidOperationException(
                "At least four players are required.")
        };

        return state.Players.Any(player => getScore(player) >= requiredScore);
    }
}