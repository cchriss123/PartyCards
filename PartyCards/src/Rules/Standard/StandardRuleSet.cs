using PartyCards.Models;
using PartyCards.Phases;

namespace PartyCards.Rules.Standard;

public sealed class StandardRuleSet(
    int greenCardCount = 1,
    int handSize = 7,
    Func<GameState, Task<CardSubmission>>? selectWinnerAsync = null,
    bool judgeSubmits = false) : IRuleSet
{
    public IReadOnlyList<IGamePhase> Phases { get; } =
    [
        new DrawCardsPhase(
            CardType.Green, 
            greenCardCount,
            judgeSubmits ? null : StandardRoundActions.NotifyJudgeOfRoleAndCardsAsync
            ),
        new SubmitCardsPhase(
            judgeSubmits ? (_, _) => true : (player, state) => player != state.Judge,
            StandardRoundActions.SelectCardAsync
            ),
        new ShuffleSubmissionsPhase(),
        new SelectWinnerPhase(
            selectWinnerAsync ?? StandardRoundActions.GetWinningSubmissionAsync,
            StandardRoundActions.AnnounceWinnerAsync
            ),
        new RefillPhase(CardType.Red, handSize),
        new RotateJudgePhase()
    ];

    public Task SetupAsync(GameState state) => StandardGameSetup.SetupAsync(state, CardType.Red, handSize);

    public int GetScore(Player player)
    {
        return player.AwardedCards.Count;
    }

    public bool IsGameOver(GameState state)
    {
        return StandardWinCondition.IsGameOver(state, GetScore);
    }

    public IReadOnlyList<CardType> RequiredCardTypes { get; } =
        [CardType.Red, CardType.Green];

}
