using PartyCards.Models;
using PartyCards.Phases;

namespace PartyCards.Rules;

public sealed class StandardRuleSet : IRuleSet
{
    public IReadOnlyList<IGamePhase> Phases { get; } =
    [
        new DrawCardsPhase(CardType.Green, 1),
        new SubmitCardsPhase((player, state) => player != state.Judge),
        new ShuffleSubmissionsPhase(),
        new SelectWinnerPhase(JudgeWinnerSelection.SelectAsync),
        new RefillPhase(CardType.Red, 7),
        new RotateJudgePhase()
    ];

    public bool IsGameOver(GameState state)
    {
        int requiredScore = state.Players.Count switch
        {
            4 => 8,
            5 => 7,
            6 => 6,
            7 => 5,
            >= 8 => 4,
            _ => throw new InvalidOperationException(
                "At least four players are required.")
        };

        return state.Players.Any(
            player => player.AwardedCards.Count >= requiredScore);
    }
}