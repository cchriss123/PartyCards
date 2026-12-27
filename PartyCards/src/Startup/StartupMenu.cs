using PartyCards.GamePresentation;

namespace PartyCards.Startup;

public enum StartupMode
{
    Host = 1,
    Join = 2,
    Simulate = 3,
    Exit = 4
}

public enum GameVariant
{
    ApplesToApples = 1,
    TwoForOneApples = 2,
    ApplesEyeView = 3,
    BadHarvest = 4,
    CardsAgainstHumanity = 5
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
        Console.WriteLine("""

            ========== Game variant ==========
            1. Apples to Apples
            2. Two-for-One Apples (match both green cards with one red card)
            3. Apple's Eye View (the judge adopts a different perspective each round)
            4. Bad Harvest (discard and replace three cards after each full judge rotation)
            5. Cards Against Humanity
            """);

        return (GameVariant)ReadNumber(
            "Choose a variant", 1, Enum.GetValues<GameVariant>().Length,
            defaultValue: (int)GameVariant.ApplesToApples);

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
