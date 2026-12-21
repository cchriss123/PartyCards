using PartyCards.Models;

namespace PartyCards.Interactions;

public sealed record GameNotification(string Message, IReadOnlyList<Card> ContextCards);