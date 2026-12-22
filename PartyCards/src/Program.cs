using PartyCards.Engine;
using PartyCards.Interactions;
using PartyCards.Loading;
using PartyCards.Models;
using PartyCards.Networking;
using PartyCards.Presentation;
using PartyCards.Rules.Standard;
using PartyCards.Startup;

namespace PartyCards;

public static class Program
{
    private const int Port = 2048;

    public static Task Main()
    {
        int botCount = 3;
        int humanCount = 1;

        IGameUi ui = new ConsoleUi();

        if (humanCount == 0)
            return RunBotGameAsync(botCount, ui);

        var client = new GameClient("localhost", Port, ui);

        return Task.WhenAll(
            RunServerAsync(botCount, humanCount),
            client.RunAsync());
    }

    private static async Task RunBotGameAsync(int botCount, IGameUi ui)
    {
        var bots = await GameLobby.CreatePlayersAsync(botCount, []);
        var result = await RunGameAsync(bots);

        ui.ShowGameResult(result);
    }

    private static async Task RunServerAsync(int botCount, int humanCount)
    {
        using var server = new GameServer(Port);

        var connections = await server.AcceptConnectionsAsync(humanCount);
        var players = await GameLobby.CreatePlayersAsync(botCount, connections);
        var result = await RunGameAsync(players);

        await SendResultsAsync(players, result);
    }

    private static async Task<GameResult> RunGameAsync(IReadOnlyList<Player> players)
    {
        var state = new GameState(players, StandardDeckLoader.Load());
        var ruleSet = new StandardRuleSet();
        var engine = new GameEngine(ruleSet, state);

        await engine.RunAsync();

        var scores = players.Select(player =>
            new PlayerScore(player.Name, ruleSet.GetScore(player)));

        return new GameResult(state.RoundNumber, [.. scores]);
    }

    private static Task SendResultsAsync(
        IReadOnlyList<Player> players, GameResult result)
    {
        var tasks = players.Select(player =>
            player.Interaction.ShowGameResultAsync(result));

        return Task.WhenAll(tasks);
    }
}