namespace PartyCards.Models.Requests;

public sealed record TextRequest(string Prompt, IReadOnlyList<Card> ContextCards);