namespace PartyCards.Interactions;

public sealed record GameResult(
    int RoundCount,
    IReadOnlyList<PlayerScore> Scores);

public sealed record PlayerScore(string Name, int Score);