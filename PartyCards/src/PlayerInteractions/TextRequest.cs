using PartyCards.Models;

namespace PartyCards.PlayerInteractions;

public sealed record TextRequest(string Prompt, IReadOnlyList<Card> ContextCards);