using PartyCards.Models;
using PartyCards.Phases;
using PartyCards.Rules.Standard;

namespace PartyCards.Rules.BadHarvest;

public sealed class BadHarvestRuleSet(
    int greenCardCount = 1,
    int handSize = 7,
    Func<GameState, Task<CardSubmission>>? selectWinnerAsync = null,
    bool judgeSubmits = false) : IRuleSet
{
    public IReadOnlyList<IGamePhase> Phases { get; } =
    [
        new DiscardCardsPhase(
            IsBadHarvestRound,
            BadHarvestRoundActions.SelectDiscardCardsAsync),
        new RefillPhase(CardType.Red, handSize),

        new DrawCardsPhase(
            CardType.Green, greenCardCount,
            judgeSubmits ? null : StandardRoundActions.NotifyJudgeOfRoleAndCardsAsync),
        new SubmitCardsPhase(
            (player, state) => judgeSubmits || player != state.Judge,
            StandardRoundActions.SelectCardAsync),
        new ShuffleSubmissionsPhase(),
        new SelectWinnerPhase(
            selectWinnerAsync ?? StandardRoundActions.GetWinningSubmissionAsync,
            StandardRoundActions.AnnounceWinnerAsync),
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

    private static bool IsBadHarvestRound(GameState state)
    {
        return state.RoundNumber > 0
               && state.RoundNumber % state.Players.Count == 0;
    }

    public IReadOnlyList<CardType> RequiredCardTypes { get; } =
        [CardType.Red, CardType.Green];

}
