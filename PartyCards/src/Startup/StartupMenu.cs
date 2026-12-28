using System.Text;
using PartyCards.GamePresentation;
using PartyCards.Models;

namespace PartyCards.Startup;

public enum StartupMode
{
    Host = 1,
    Join = 2,
    Simulate = 3,
    Exit = 4
}

public static class StartupMenu
{
    public static StartupMode ChooseMode()
    {
        Console.WriteLine("""

            ========== PartyCards ==========
            1. Host a game
            2. Join a game
            3. Simulate a game with bots
            4. Exit
            """);

        return (StartupMode)ReadNumber("Choose a mode", 1, 4);
    }

    public static GameVariant ChooseVariant()
    {
        var variants = GameVariant.All;
        var menu = new StringBuilder();

        menu.AppendLine();
        menu.AppendLine("========== Game variant ==========");

        for (int i = 0; i < variants.Count; i++)
        {
            var variant = variants[i];
            menu.AppendLine($"{i + 1}. {variant.Name} ({variant.Description})");
        }

        Console.Write(menu.ToString());

        int choice = ReadNumber("Choose a variant", 1, variants.Count, defaultValue: 1);
        var selected = variants[choice - 1];

        Console.WriteLine("""

            ========== Winner selection ==========
            1. Judge decides
            2. Everyone votes
            """);

        int mode = ReadNumber("Choose how to pick the winner", 1, 2, defaultValue: 1);

        return selected with { UsePlayerVoting = mode == 2 };
    }

    public static string ReadHostAddress()
    {
        while (true)
        {
            var address = ReadInput("Server IP or hostname [localhost]");

            if (address.Length == 0)
                return "localhost";

            if (Uri.CheckHostName(address) != UriHostNameType.Unknown)
                return address;

            Console.WriteLine("Enter an IP address or hostname without a port or URL.");
        }
    }

    public static int ReadHumanCount()
    {
        return ReadNumber("Human players including yourself", 1, GameLobby.MaxPlayers, defaultValue: 1);
    }

    public static int ReadBotCount(int humanCount)
    {
        int minimum = Math.Max(0, GameLobby.MinPlayers - humanCount);
        int maximum = GameLobby.MaxPlayers - humanCount;

        if (maximum == 0)
            return 0;

        return ReadNumber("Bots", minimum, maximum, defaultValue: minimum);
    }

    public static void WaitForReturn()
    {
        Console.WriteLine("""

            Press Enter to return to the menu...
            """);
        Console.ReadLine();
    }

    private static int ReadNumber(
        string prompt, int minimum, int maximum, int? defaultValue = null)
    {
        if (defaultValue.HasValue)
            prompt += $" [{defaultValue}]";

        while (true)
        {
            var input = ReadInput(prompt);

            if (input.Length == 0 && defaultValue.HasValue)
                return defaultValue.Value;

            if (int.TryParse(input, out int value) && value >= minimum && value <= maximum)
                return value;

            Console.WriteLine($"Enter a number from {minimum} to {maximum}.");
        }
    }

    private static string ReadInput(string prompt)
    {
        Console.Write($"{prompt}: ");
        var input = ConsoleInput.ReadLine() ?? throw new OperationCanceledException("Console input closed.");
        return input.Trim();
    }
}
