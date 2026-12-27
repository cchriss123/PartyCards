using PartyCards.Models;
using PartyCards.Phases;
using PartyCards.Rules.Standard;

namespace PartyCards.Rules.CardsAgainstHumanity;

public sealed class CahRuleSet(int handSize = 10) : IRuleSet
{
    public IReadOnlyList<CardType> RequiredCardTypes { get; } =
        [CardType.Black, CardType.White];

    public IReadOnlyList<IGamePhase> Phases { get; } =
    [
        new DrawCardsPhase(
            CardType.Black, 1,
            StandardRoundActions.NotifyJudgeAsync),
        new SubmitCardsPhase(
            (player, state) => player != state.Judge,
            CahRoundActions.SelectCardsAsync),
        new ShuffleSubmissionsPhase(),
        new SelectWinnerPhase(
            CahRoundActions.GetWinningSubmissionAsync,
            CahRoundActions.AnnounceWinnerAsync),
        new RefillPhase(CardType.White, handSize),
        new RotateJudgePhase()
    ];

    public Task SetupAsync(GameState state) =>
        StandardGameSetup.SetupAsync(state, CardType.White, handSize);

    public int GetScore(Player player) => player.AwardedCards.Count;

    public bool IsGameOver(GameState state) =>
        StandardWinCondition.IsGameOver(state, GetScore);
}