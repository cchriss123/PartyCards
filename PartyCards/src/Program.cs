using System.Net.Sockets;
using System.Text.Json;
using PartyCards.Engine;
using PartyCards.GamePresentation;
using PartyCards.PlayerInteractions;
using PartyCards.Loading;
using PartyCards.Models;
using PartyCards.Networking;
using PartyCards.Startup;

namespace PartyCards;

public static class Program
{
    private const int Port = 2048;

    public static async Task Main()
    {
        IGameUi ui = new ConsoleUi();

        while (true)
        {
            try
            {
                switch (StartupMenu.ChooseMode())
                {
                    case StartupMode.Host:
                        await RunHostAsync(ui);
                        break;

                    case StartupMode.Join:
                        var address = StartupMenu.ReadHostAddress();
                        var guest = new GameClient(address, Port, ui);
                        await guest.RunAsync();
                        break;

                    case StartupMode.Simulate:
                        await RunBotGameAsync(ui);
                        break;

                    case StartupMode.Exit:
                        return;
                }

                StartupMenu.WaitForReturn();
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (SocketException error) when (error.SocketErrorCode == SocketError.AddressAlreadyInUse)
            {
                ui.ShowWarning($"Port {Port} is already in use. Try joining the existing game.");
            }
            catch (Exception error) when (error is IOException or SocketException
                                         or TimeoutException or JsonException
                                         or InvalidDataException)
            {
                ui.ShowWarning($"{error.Message} Returning to the main menu...");
            }
        }
    }

    private static async Task RunHostAsync(IGameUi ui)
    {
        int humanCount = StartupMenu.ReadHumanCount();
        int botCount = StartupMenu.ReadBotCount(humanCount);
        var variant = StartupMenu.ChooseVariant();

        using var server = new GameServer(Port, allowOtherDevices: humanCount > 1);
        server.Start();

        var hostClient = new GameClient("127.0.0.1", Port, ui);
        var serverTask = RunServerAsync(server, botCount, humanCount, variant);
        var clientTask = hostClient.RunAsync();

        // Inner await waits for either task, outer await throws if it failed.
        await await Task.WhenAny(serverTask, clientTask);

        // If successful, wait for the remaining task.
        await Task.WhenAll(serverTask, clientTask);
    }

    private static async Task RunBotGameAsync(IGameUi ui)
    {
        int botCount = StartupMenu.ReadBotCount(humanCount: 0);
        var variant = StartupMenu.ChooseVariant();

        var bots = GameLobby.CreateBots(botCount);
        var result = await RunGameAsync(bots, variant);

        ui.ShowGameResult(result);
    }

    private static async Task RunServerAsync(
        GameServer server, int botCount, int humanCount, GameVariant variant)
    {
        var players = await GameLobby.CreatePlayersAsync(server, botCount, humanCount);
        var result = await RunGameAsync(players, variant);

        await SendResultsAsync(players, result);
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

    private static Task SendResultsAsync(
        IReadOnlyList<Player> players, GameResult result)
    {
        var tasks = players.Select(player =>
            player.Controller.ShowGameResultAsync(result));

        return Task.WhenAll(tasks);
    }
}
