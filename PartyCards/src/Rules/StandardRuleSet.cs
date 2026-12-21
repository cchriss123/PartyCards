using PartyCards.Models;
using PartyCards.Phases;

namespace PartyCards.Rules;

public sealed class StandardRuleSet(
    int greenCardCount = 1,
    int handSize = 7
    ) : IRuleSet
{
    public IReadOnlyList<IGamePhase> Phases { get; } =
    [
        new DrawCardsPhase(CardType.Green, greenCardCount),
        new SubmitCardsPhase((player, state) => player != state.Judge),
        new ShuffleSubmissionsPhase(),
        new SelectWinnerPhase(JudgeWinnerSelection.SelectAsync),
        new RefillPhase(CardType.Red, handSize),
        new RotateJudgePhase()
    ];
    
    // public IReadOnlyList<IGamePhase> Phases { get; } =
    // [
    //     new DrawCardsPhase(CardType.Green, greenCardCount, broadcast),
    //     new SubmitCardsPhase((player, state) => player != state.Judge),
    //     new ShuffleSubmissionsPhase(broadcast),
    //     new SelectWinnerPhase(JudgeWinnerSelection.SelectAsync, broadcast),
    //     new RefillPhase(CardType.Red, handSize),
    //     new RotateJudgePhase()
    // ];

    public Task SetupAsync(GameState state) => StandardGameSetup.SetupAsync(state, handSize);

    public bool IsGameOver(GameState state) => StandardWinCondition.IsGameOver(state);
}