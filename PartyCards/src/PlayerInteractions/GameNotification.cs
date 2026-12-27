using PartyCards.Models;

namespace PartyCards.PlayerInteractions;

public sealed record GameNotification(string Message, IReadOnlyList<Card> ContextCards);