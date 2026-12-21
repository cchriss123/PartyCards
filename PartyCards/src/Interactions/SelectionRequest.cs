using PartyCards.Models;

namespace PartyCards.Interactions;

public sealed record SelectionRequest(
    string Prompt,
    IReadOnlyList<Card> CardOptions,
    IReadOnlyList<Card> ContextCards
    );