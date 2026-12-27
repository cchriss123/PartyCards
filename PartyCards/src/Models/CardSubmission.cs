
namespace PartyCards.Models;

public sealed record CardSubmission(
    Player Player,
    IReadOnlyList<Card> Cards);