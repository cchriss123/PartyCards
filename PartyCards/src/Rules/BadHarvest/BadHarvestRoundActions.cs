using PartyCards.Interactions;
using PartyCards.Models;

namespace PartyCards.Rules.BadHarvest;

public static class BadHarvestRoundActions
{
    public static async Task<IReadOnlyList<Card>> SelectDiscardCardsAsync(Player player)
    {
        var request = new SelectionRequest(
            "Choose three cards to discard",
            player.Hand,
            [],
            SelectionCount: 3);
        
        var indexes = await player.Interaction.SelectIndexesAsync(request);
        
        return [.. indexes.Select(index => player.Hand[index])];
    }
    
}