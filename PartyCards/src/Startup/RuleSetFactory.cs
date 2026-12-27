using PartyCards.Rules;
using PartyCards.Rules.ApplesEyeView;
using PartyCards.Rules.BadHarvest;
using PartyCards.Rules.CardsAgainstHumanity;
using PartyCards.Rules.Standard;

namespace PartyCards.Startup;

public static class RuleSetFactory
{
    public static IRuleSet Create(GameVariant variant)
    {
        return variant switch
        {
            GameVariant.ApplesToApples => new StandardRuleSet(),
            GameVariant.TwoForOneApples => new StandardRuleSet(greenCardCount: 2),
            GameVariant.ApplesEyeView => new StandardRuleSet(
                selectWinnerAsync: ApplesEyeViewRoundActions.GetWinningSubmissionAsync),            
            GameVariant.BadHarvest => new BadHarvestRuleSet(),
            GameVariant.CardsAgainstHumanity => new CahRuleSet(),
            
            _ => throw new ArgumentOutOfRangeException(nameof(variant), variant, "Unknown game variant.")
        };
    }
}
