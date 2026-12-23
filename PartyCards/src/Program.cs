using System.Net.Sockets;
using System.Text.Json;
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
        IGameUi ui = new ConsoleUi();

        while (true)
        {
            try
            {
                switch (ConsoleMenu.ChooseMode())
                {
                    case StartupMode.Host:
                        await RunHostAsync(ui);
                        break;

                    case StartupMode.Join:
                        var address = ConsoleMenu.ReadHostAddress();
                        var guest = new GameClient(address, Port, ui);
                        await guest.RunAsync();
                        break;

                    case StartupMode.Simulate:
                        var botCount = ConsoleMenu.ReadBotCount(humanCount: 0);
                        await RunBotGameAsync(botCount, ui);
                        break;

                    case StartupMode.Exit:
                        return;
                }

                ConsoleMenu.WaitForReturn();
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
                ui.ShowWarning(error.Message);
            }
        }
    }

    private static async Task RunHostAsync(IGameUi ui)
    {
        int humanCount = ConsoleMenu.ReadHumanCount();
        int botCount = ConsoleMenu.ReadBotCount(humanCount);

        using var server = new GameServer(Port, allowOtherDevices: humanCount > 1);
        server.Start();

        var hostClient = new GameClient("127.0.0.1", Port, ui);
        var serverTask = RunServerAsync(server, botCount, humanCount);
        var clientTask = hostClient.RunAsync();

        // Surface a failure immediately so disposal can release the other side.
        var first = await Task.WhenAny(serverTask, clientTask);
        await first;
        await Task.WhenAll(serverTask, clientTask);
    }

    private static async Task RunBotGameAsync(int botCount, IGameUi ui)
    {
        var bots = await GameLobby.CreatePlayersAsync(botCount, []);
        var result = await RunGameAsync(bots);

        ui.ShowGameResult(result);
    }

    private static async Task RunServerAsync(GameServer server, int botCount, int humanCount)
    {
        var connections = await server.AcceptConnectionsAsync(humanCount);
        var players = await GameLobby.CreatePlayersAsync(botCount, connections);
        var result = await RunGameAsync(players);

        await SendResultsAsync(players, result);
    }

    private static async Task<GameResult> RunGameAsync(
        IReadOnlyList<Player> players)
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


