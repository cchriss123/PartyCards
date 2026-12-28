namespace PartyCards.Models;

public sealed class GameState(IReadOnlyList<Player> players, IReadOnlyDictionary<CardType, Deck> decks)
{
    public IReadOnlyList<Player> Players { get; } = players;
    public IReadOnlyDictionary<CardType, Deck> Decks { get; } = decks;
    public List<Card> ActiveCards { get; } = [];
    public List<CardSubmission> Submissions { get; } = [];

    public int RoundNumber { get; set; }
    public int JudgeIndex { get; set; }
    
    public Player Judge => Players[JudgeIndex];
}