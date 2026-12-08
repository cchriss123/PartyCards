using PartyCards.Models;
using PartyCards.Phases;

namespace PartyCards.Rules;

public sealed class StandardRuleSet(int greenCardCount = 1) : IRuleSet
{
    public IReadOnlyList<IGamePhase> Phases { get; } =
    [
        new DrawCardsPhase(CardType.Green, greenCardCount),
        new SubmitCardsPhase((player, state) => player != state.Judge),
        new ShuffleSubmissionsPhase(),
        new SelectWinnerPhase(JudgeWinnerSelection.SelectAsync),
        new RefillPhase(CardType.Red, 7),
        new RotateJudgePhase()
    ];
    public bool IsGameOver(GameState state) => StandardWinCondition.IsGameOver(state);
}