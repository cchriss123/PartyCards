namespace PartyCards.Models.Requests;

public sealed record SelectionRequest(
    string Prompt,
    IReadOnlyList<Card> Options,
    IReadOnlyList<Card> Context
    );