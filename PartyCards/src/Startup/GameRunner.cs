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
        ArgumentOutOfRangeException.ThrowIfLessThan(humanCount, 1);
        GameLobby.ValidateCounts(botCount, humanCount);

        var server = new GameServer(Port, allowOtherDevices: humanCount > 1);
        Task session = Task.CompletedTask;

        try
        {
            server.Start();
            var serverTask = RunServerAsync(server, botCount, humanCount, variant);
            var clientTask = JoinGameAsync("127.0.0.1", ui);
            session = Task.WhenAll(serverTask, clientTask);

            // Inner await waits for either task, outer await throws if it failed.
            await await Task.WhenAny(serverTask, clientTask);
            await session;
        }
        finally
        {
            // Close both ends before the menu reads input again. Keep the original error.
            server.Dispose();
            await session.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }

    public static Task JoinGameAsync(string address, IGameUi ui)
    {
        var client = new GameClient(address, Port, ui);
        return client.RunAsync();
    }

    public static async Task RunBotGameAsync(
        int botCount, GameVariant variant, IGameUi ui)
    {
        GameLobby.ValidateCounts(botCount, humanCount: 0);
        var bots = GameLobby.CreateBots(botCount);
        var info = new GameInfo(variant, bots.Count);

        ui.ShowGameInfo(info);
        var result = await RunGameAsync(bots, info);

        ui.ShowGameResult(result);
    }

    private static async Task RunServerAsync(
        GameServer server, int botCount, int humanCount, GameVariant variant)
    {
        var players = await GameLobby.CreatePlayersAsync(server, botCount, humanCount);
        var info = new GameInfo(variant, players.Count);
        var result = await RunGameAsync(players, info);

        await Task.WhenAll(players.Select(player =>
            player.Controller.ShowGameResultAsync(result)));
    }

    private static async Task<GameResult> RunGameAsync(
        IReadOnlyList<Player> players, GameInfo info)
    {
        var ruleSet = RuleSetFactory.Create(
            info.Variant.Id, info.Variant.UsePlayerVoting);
        var decks = DeckFactory.Create(ruleSet.RequiredCardTypes);

        var state = new GameState(players, decks);
        var engine = new GameEngine(ruleSet, state);

        await Task.WhenAll(players.Select(player =>
            player.Controller.ShowGameInfoAsync(info)));

        await engine.RunAsync();

        var scores = players.Select(player =>
            new PlayerScore(player.Name, ruleSet.GetScore(player)));

        return new GameResult(state.RoundNumber, [.. scores]);
    }
}