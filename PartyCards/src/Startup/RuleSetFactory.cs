using PartyCards.Models;
using PartyCards.Rules;
using PartyCards.Rules.ApplesEyeView;
using PartyCards.Rules.BadHarvest;
using PartyCards.Rules.CardsAgainstHumanity;
using PartyCards.Rules.Standard;

namespace PartyCards.Startup;

public static class RuleSetFactory
{
    public static IRuleSet Create(GameVariantId variant, bool usePlayerVoting = false)
    {
        if (usePlayerVoting)
            return CreateVotingRuleSet(variant);

        return variant switch
        {
            GameVariantId.ApplesToApples => new StandardRuleSet(),
            GameVariantId.TwoForOneApples => new StandardRuleSet(greenCardCount: 2),
            GameVariantId.ApplesEyeView => new StandardRuleSet(
                selectWinnerAsync: ApplesEyeViewRoundActions.GetWinningSubmissionAsync),
            GameVariantId.BadHarvest => new BadHarvestRuleSet(),
            GameVariantId.CardsAgainstHumanity => new CahRuleSet(),

            _ => throw new ArgumentOutOfRangeException(nameof(variant), variant, "Unknown game variant.")
        };
    }

    private static IRuleSet CreateVotingRuleSet(GameVariantId variant)
    {
        return variant switch
        {
            GameVariantId.ApplesToApples => new StandardRuleSet(
                selectWinnerAsync: StandardRoundActions.GetWinnerByVoteAsync,
                judgeSubmits: true),

            GameVariantId.TwoForOneApples => new StandardRuleSet(
                greenCardCount: 2,
                selectWinnerAsync: StandardRoundActions.GetWinnerByVoteAsync,
                judgeSubmits: true),

            GameVariantId.ApplesEyeView => new StandardRuleSet(
                selectWinnerAsync: ApplesEyeViewRoundActions.GetWinnerByVoteAsync,
                judgeSubmits: true),

            GameVariantId.BadHarvest => new BadHarvestRuleSet(
                selectWinnerAsync: StandardRoundActions.GetWinnerByVoteAsync,
                judgeSubmits: true),

            GameVariantId.CardsAgainstHumanity => new CahRuleSet(
                selectWinnerAsync: CahRoundActions.GetWinnerByVoteAsync,
                judgeSubmits: true),

            _ => throw new ArgumentOutOfRangeException(nameof(variant), variant, "Unknown game variant.")
        };
    }
}
