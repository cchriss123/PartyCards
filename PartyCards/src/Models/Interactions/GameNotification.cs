namespace PartyCards.Models.Interactions;

public sealed record GameNotification(string Message, IReadOnlyList<Card> ContextCards);