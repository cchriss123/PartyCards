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
        GameServer server, int botCount, int humanCount,
        TimeSpan? registrationTimeout = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(humanCount, 1);
        ValidateCounts(botCount, humanCount);
        using var deadline = new CancellationTokenSource(
            registrationTimeout ?? TimeSpan.FromMinutes(2));
        using var lobby = CancellationTokenSource.CreateLinkedTokenSource(
            deadline.Token, cancellationToken);

        var players = new Player[humanCount];
        var registrations = new List<Task>();
        int remaining = humanCount;

        try
        {
            for (int id = 0; id < humanCount; id++)
            {
                var connection = await server.AcceptConnectionAsync(lobby.Token);
                registrations.Add(RegisterAsync(id, connection));
            }
        }
        catch (OperationCanceledException) when (lobby.IsCancellationRequested)
        {
            // Report the original registration error or timeout below.
        }
        finally
        {
            server.StopAcceptingConnections();
            if (registrations.Count < humanCount)
                lobby.Cancel();

            // Finish all reads before the game starts or the server is disposed.
            await Task.WhenAll(registrations);
        }

        cancellationToken.ThrowIfCancellationRequested();
        if (deadline.IsCancellationRequested)
            throw new TimeoutException("Timed out waiting for players to join and enter their names.");

        return [.. players, .. CreateBots(botCount, humanCount)];

        async Task RegisterAsync(int id, NetworkConnection connection)
        {
            try
            {
                var controller = new NetworkPlayerController(connection);
                var name = await controller.EnterTextAsync(
                    new TextRequest("Enter your name:", []), lobby.Token);

                players[id] = new Player(id, name, controller);
                await controller.SetStatusAsync("Waiting for other players to register...");

                // Watch registered players until the last player is ready.
                if (Interlocked.Decrement(ref remaining) > 0)
                    await connection.WaitForDisconnectAsync(lobby.Token);
            }
            catch (OperationCanceledException) when (lobby.IsCancellationRequested)
            {
                // A different registration finished the lobby.
            }
            finally
            {
                // The last ready player or the first failure releases all other waits.
                lobby.Cancel();
            }
        }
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
