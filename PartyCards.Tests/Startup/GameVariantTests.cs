using PartyCards.Models;
using PartyCards.Startup;

namespace PartyCards.Tests.Startup;

[Collection("Console selection")]
public class GameVariantTests
{
    [Fact]
    public void EveryVariantAppearsOnceAndHasRules()
    {
        var ids = GameVariant.All.Select(variant => variant.Id).Order().ToArray();
        Assert.Equal(Enum.GetValues<GameVariantId>(), ids);
        Assert.Equal(GameVariantId.ApplesToApples, GameVariant.All[0].Id);

        foreach (var variant in GameVariant.All)
        {
            Assert.False(string.IsNullOrWhiteSpace(variant.Name));
            Assert.False(string.IsNullOrWhiteSpace(variant.Description));
            Assert.NotNull(RuleSetFactory.Create(variant.Id));
            Assert.NotNull(RuleSetFactory.Create(variant.Id, usePlayerVoting: true));
        }
    }
}
