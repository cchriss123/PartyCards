using PartyCards.Models;
using PartyCards.Networking;
using PartyCards.PlayerControllers;
using PartyCards.PlayerInteractions;

namespace PartyCards.Startup;

public static class GameLobby
{
    public const int MinPlayers = 4;
    public const int MaxPlayers = 10;

    public static async Task<IReadOnlyList<Player>> CreatePlayersAsync(
        GameServer server, int botCount, int humanCount)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(humanCount, 1);
        ValidateCounts(botCount, humanCount);

        var registrations = new List<Task<Player>>();

        for (int id = 0; id < humanCount; id++)
        {
            var connection = await server.AcceptConnectionAsync();

            // Let this player enter a name while we accept the next connection.
            registrations.Add(CreateNetworkPlayerAsync(id, connection));
        }

        server.StopAcceptingConnections();

        var players = await Task.WhenAll(registrations);
        return [.. players, .. CreateBots(botCount, humanCount)];
    }

    private static async Task<Player> CreateNetworkPlayerAsync(
        int id, NetworkConnection connection)
    {
        var controller = new NetworkPlayerController(connection);
        var name = await controller.EnterTextAsync(new TextRequest("Enter your name:", []));

        await controller.SetStatusAsync("Waiting for other players to register...");

        return new Player(id, name, controller);
    }

    public static IReadOnlyList<Player> CreateBots(int botCount, int firstId = 0)
    {
        return
        [
            ..Enumerable.Range(firstId, botCount)
                .Select(id => new Player(id, $"Bot {id + 1}", new BotPlayerController()))
        ];
    }

    internal static void ValidateCounts(int botCount, int humanCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(humanCount);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(humanCount, MaxPlayers);

        if (botCount < Math.Max(0, MinPlayers - humanCount) || botCount > MaxPlayers - humanCount)
        {
            throw new ArgumentOutOfRangeException(nameof(botCount),
                $"Choose between {MinPlayers} and {MaxPlayers} players in total.");
        }
    }
}
