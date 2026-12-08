using PartyCards.Models;

namespace PartyCards.Rules;

public static class StandardWinCondition
{
    public static bool IsGameOver(GameState state)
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

        return state.Players.Any(player => player.AwardedCards.Count >= requiredScore);
    }
}