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
        }
    }

    [Fact]
    public void MenuListsEachVariantAndAcceptsOnlyDisplayedChoices()
    {
        var originalInput = Console.In;
        var originalOutput = Console.Out;
        var variants = GameVariant.All;
        using var input = new StringReader($"0\n{variants.Count + 1}\n{variants.Count}\n\n");
        using var output = new StringWriter();

        try
        {
            Console.SetIn(input);
            Console.SetOut(output);

            Assert.Equal(variants[^1], StartupMenu.ChooseVariant());
            var menu = output.ToString();
            for (int i = 0; i < variants.Count; i++)
            {
                var variant = variants[i];
                Assert.Contains($"{i + 1}. {variant.Name} ({variant.Description})", menu);
            }

            Assert.Equal(GameVariantId.ApplesToApples, StartupMenu.ChooseVariant().Id);
        }
        finally
        {
            Console.SetIn(originalInput);
            Console.SetOut(originalOutput);
        }
    }
}
