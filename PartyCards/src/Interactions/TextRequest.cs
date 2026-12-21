using PartyCards.Models;

namespace PartyCards.Interactions;

public sealed record TextRequest(string Prompt, IReadOnlyList<Card> ContextCards);