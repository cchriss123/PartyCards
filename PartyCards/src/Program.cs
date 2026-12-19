using PartyCards.Loading;
using PartyCards.Models;
using PartyCards.Engine;
using PartyCards.Networking;
using PartyCards.Presentation;
using PartyCards.Rules;

namespace PartyCards;

public static class Program
{
    public static async Task Main(string[] args)
    {
        
        
        
        var cardsPath = Path.Combine(AppContext.BaseDirectory, "Resources", "Cards");
        var redDeck = CardLoader.Load(Path.Combine(cardsPath, "redApples.txt"), CardType.Red);
        var greenDeck = CardLoader.Load(Path.Combine(cardsPath, "greenApples.txt"), CardType.Green);

        var server = new GameServer(2048);
        var client = new GameClient("localhost", 2048, new ConsoleUi());

        await Task.WhenAll(
            server.RunAsync(expectedClients: 1),
            client.RunAsync());
        
        
        
        var decks = new Dictionary<CardType, Deck>
        {
            [CardType.Red] = redDeck,
            [CardType.Green] = greenDeck
        };
        
        
        var players = Enumerable.Range(0, 4)
            .Select(id => new Player(
                id,
                $"Bot {id + 1}",
                selectIndex: _ => Task.FromResult(0),
                enterText: _ => Task.FromResult("Example text")))
            .ToList();
        
        
        var state = new GameState(players, decks);
        var ruleSet = new StandardRuleSet();
        var engine = new GameEngine(ruleSet, state);

        await engine.RunAsync();

        Console.WriteLine($"Game finished after {state.RoundNumber} rounds.");

        foreach (var player in players)
        {
            Console.WriteLine($"{player.Name}: {player.AwardedCards.Count} points");
        }
    }
}