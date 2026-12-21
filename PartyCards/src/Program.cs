using PartyCards.Engine;
using PartyCards.Interactions;
using PartyCards.Loading;
using PartyCards.Models;
using PartyCards.Networking;
using PartyCards.Presentation;
using PartyCards.Rules;
using PartyCards.Startup;

namespace PartyCards;

public static class Program
{
    private const int Port = 2048;

    public static Task Main()
    {
        int botCount = 3;
        int humanCount = 1;

        if (humanCount == 0) 
            return RunGameAsync(botCount, []);

        var client = new GameClient("localhost", Port, new ConsoleUi());


        return Task.WhenAll(
            RunServerAsync(botCount, humanCount),
            client.RunAsync());
    }

    private static async Task RunServerAsync(int botCount, int humanCount)
    {
        using var server = new GameServer(Port);

        var connections = await server.AcceptConnectionsAsync(humanCount);

        await RunGameAsync(botCount, connections);
    }

    private static async Task RunGameAsync(int botCount, IReadOnlyList<NetworkConnection> connections)
    {
        var notifier = new GameNotifier();

        var players = await GameLobby.CreatePlayersAsync(botCount, connections, notifier);

        var decks = CreateDecks();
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

    private static Dictionary<CardType, Deck> CreateDecks()
    {
        var cardsPath = Path.Combine(AppContext.BaseDirectory, "Resources", "Cards");

        return new Dictionary<CardType, Deck>
        {
            [CardType.Red] = CardLoader.Load(
                Path.Combine(cardsPath, "redApples.txt"), CardType.Red),

            [CardType.Green] = CardLoader.Load(
                Path.Combine(cardsPath, "greenApples.txt"), CardType.Green)
        };
    }
    

}