namespace PartyCards.Models.Interactions;

public sealed record TextRequest(string Prompt, IReadOnlyList<Card> ContextCards);