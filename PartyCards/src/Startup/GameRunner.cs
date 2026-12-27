using PartyCards.Engine;
using PartyCards.GamePresentation;
using PartyCards.Loading;
using PartyCards.Models;
using PartyCards.Networking;
using PartyCards.PlayerInteractions;

namespace PartyCards.Startup;

public static class GameRunner
{
    public const int Port = 2048;

    public static async Task RunHostAsync(
        int botCount, int humanCount, GameVariant variant, IGameUi ui)
    {
        using var server = new GameServer(Port, allowOtherDevices: humanCount > 1);
        server.Start();

        var serverTask = RunServerAsync(server, botCount, humanCount, variant);
        var clientTask = JoinGameAsync("127.0.0.1", ui);

        // Inner await waits for either task, outer await throws if it failed.
        await await Task.WhenAny(serverTask, clientTask);

        // If successful, wait for the remaining task.
        await Task.WhenAll(serverTask, clientTask);
    }

    public static Task JoinGameAsync(string address, IGameUi ui)
    {
        var client = new GameClient(address, Port, ui);
        return client.RunAsync();
    }

    public static async Task RunBotGameAsync(
        int botCount, GameVariant variant, IGameUi ui)
    {
        var bots = GameLobby.CreateBots(botCount);
        var result = await RunGameAsync(bots, variant);

        ui.ShowGameResult(result);
    }

    private static async Task RunServerAsync(
        GameServer server, int botCount, int humanCount, GameVariant variant)
    {
        var players = await GameLobby.CreatePlayersAsync(server, botCount, humanCount);
        var result = await RunGameAsync(players, variant);

        await Task.WhenAll(players.Select(player =>
            player.Controller.ShowGameResultAsync(result)));
    }

    private static async Task<GameResult> RunGameAsync(
        IReadOnlyList<Player> players, GameVariant variant)
    {
        var ruleSet = RuleSetFactory.Create(variant);
        var decks = DeckFactory.Create(ruleSet.RequiredCardTypes);

        var state = new GameState(players, decks);
        var engine = new GameEngine(ruleSet, state);

        await engine.RunAsync();

        var scores = players.Select(player =>
            new PlayerScore(player.Name, ruleSet.GetScore(player)));

        return new GameResult(state.RoundNumber, [.. scores]);
    }
}