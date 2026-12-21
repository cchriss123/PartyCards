using PartyCards.Models;
using PartyCards.Phases;

namespace PartyCards.Rules.Standard;

public sealed class StandardRuleSet(
    int greenCardCount = 1,
    int handSize = 7
    ) : IRuleSet
{
    public IReadOnlyList<IGamePhase> Phases { get; } =
    [
        new DrawCardsPhase(CardType.Green, greenCardCount, StandardPlayerInteractions.NotifyJudgeAsync),
        new SubmitCardsPhase((player, state) => player != state.Judge, StandardPlayerInteractions.SelectCardAsync),
        new ShuffleSubmissionsPhase(),
        new SelectWinnerPhase(StandardPlayerInteractions.SelectWinnerAsync),
        new RefillPhase(CardType.Red, handSize),
        new RotateJudgePhase()
    ];

    public Task SetupAsync(GameState state) => StandardGameSetup.SetupAsync(state, handSize);

    public bool IsGameOver(GameState state) => StandardWinCondition.IsGameOver(state);
}