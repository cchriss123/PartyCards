using PartyCards.Models;
using PartyCards.PlayerInteractions;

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
        
        var indexes = await player.Controller.SelectIndexesAsync(request);
        
        return [.. indexes.Select(index => player.Hand[index])];
    }
    
}