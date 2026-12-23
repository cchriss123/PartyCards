using PartyCards.Interactions;
using PartyCards.Models;
using PartyCards.Networking;

namespace PartyCards.Startup;

public static class GameLobby
{
    public static async Task<IReadOnlyList<Player>> CreatePlayersAsync(
        GameServer server, int botCount, int humanCount)
    {
        var registrations = new List<Task<Player>>();

        for (int id = 0; id < humanCount; id++)
        {
            var connection = await server.AcceptConnectionAsync();

            // Let this player enter a name while we accept the next connection.
            registrations.Add(CreateNetworkPlayerAsync(id, connection));
        }

        server.StopAcceptingConnections();

        var networkPlayers = await Task.WhenAll(registrations);
        var players = networkPlayers.ToList();
        players.AddRange(CreateBots(botCount, players.Count));

        return players;
    }

    public static IReadOnlyList<Player> CreateBots(int botCount, int firstId = 0)
    {
        return Enumerable.Range(firstId, botCount).Select(CreateBot).ToList();
    }

    private static Player CreateBot(int id)
    {
        var interaction = new PlayerInteraction(
            SelectIndexAsync: _ => Task.FromResult(0),
            EnterTextAsync: _ => Task.FromResult("Example text"),
            NotifyAsync: _ => Task.CompletedTask,
            ShowGameResultAsync: _ => Task.CompletedTask,
            SetStatusAsync: _ => Task.CompletedTask);

        return new Player(id, $"Bot {id + 1}", interaction);
    }

    private static async Task<Player> CreateNetworkPlayerAsync(
        int id, NetworkConnection connection)
    {
        var networkPlayer = new NetworkPlayer(connection);
        var interaction = new PlayerInteraction(
            networkPlayer.SelectIndexAsync,
            networkPlayer.EnterTextAsync,
            networkPlayer.SendNotificationAsync,
            networkPlayer.SendGameResultAsync,
            networkPlayer.SendStatusAsync);

        var name = await interaction.EnterTextAsync(new TextRequest("Enter your name:", []));

        await interaction.SetStatusAsync("Waiting for other players to register...");

        return new Player(id, name, interaction);
    }
}
