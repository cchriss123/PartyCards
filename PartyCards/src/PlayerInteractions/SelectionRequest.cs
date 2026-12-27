using PartyCards.Models;

namespace PartyCards.PlayerInteractions;

public sealed record SelectionRequest(
    string Prompt,
    IReadOnlyList<Card> CardOptions,
    IReadOnlyList<Card> ContextCards,
    int SelectionCount = 1)
{
    public void ValidateSelectionCount()
    {
        if (SelectionCount < 1 || SelectionCount > CardOptions.Count)
            throw new InvalidOperationException(
                $"Cannot select {SelectionCount} cards from {CardOptions.Count} options.");
    }
}
