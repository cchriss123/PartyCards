namespace PartyCards.Models.Requests;

public sealed record SelectionRequest(
    string Prompt,
    IReadOnlyList<Card> CardOptions,
    IReadOnlyList<Card> ContextCards
    );