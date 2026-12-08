namespace PartyCards.Models;

public sealed record SelectionRequest(
    string Prompt,
    IReadOnlyList<Card> Options,
    IReadOnlyList<Card> Context);