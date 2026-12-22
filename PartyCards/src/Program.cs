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

    public static async Task Main()
    {
        int botCount = 3;
        int humanCount = 1;

        IGameUi ui = new ConsoleUi();

        if (humanCount == 0)
        {
            var bots = await GameLobby.CreatePlayersAsync(botCount, []);
            var summary = await RunGameAsync(bots, ui);

            ui.ShowNotification(summary);
            return;
        }

        var client = new GameClient("localhost", Port, ui);

        await Task.WhenAll(RunServerAsync(botCount, humanCount, ui), client.RunAsync());
    }

    private static async Task RunServerAsync(
        int botCount, int humanCount, IGameUi ui)
    {
        using var server = new GameServer(Port);

        var connections = await server.AcceptConnectionsAsync(humanCount);
        var players = await GameLobby.CreatePlayersAsync(botCount, connections);

        var summary = await RunGameAsync(players, ui);

        var tasks = players.Select(player =>
            player.Interaction.NotifyAsync(summary));

        await Task.WhenAll(tasks);
    }

    private static async Task<GameNotification> RunGameAsync(
        IReadOnlyList<Player> players, IGameUi ui)
    {
        var state = new GameState(players, StandardDeckLoader.Load());
        var ruleSet = new StandardRuleSet();
        var engine = new GameEngine(ruleSet, state);

        await engine.RunAsync();

        return ui.CreateGameSummary(state, ruleSet.GetScore);
    }
}