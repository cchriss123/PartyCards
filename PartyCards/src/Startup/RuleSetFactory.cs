using PartyCards.Models;
using PartyCards.Rules;
using PartyCards.Rules.ApplesEyeView;
using PartyCards.Rules.BadHarvest;
using PartyCards.Rules.CardsAgainstHumanity;
using PartyCards.Rules.Standard;

namespace PartyCards.Startup;

public static class RuleSetFactory
{
    public static IRuleSet Create(GameVariantId variant)
    {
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
}
