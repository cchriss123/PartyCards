namespace PartyCards.Presentation;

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
        return ReadNumber("Human players including yourself", 1, defaultValue: 1);
    }

    public static int ReadBotCount(int humanCount)
    {
        int minimum = Math.Max(0, 4 - humanCount);

        return ReadNumber("Bots", minimum, defaultValue: minimum);
    }

    public static void WaitForReturn()
    {
        Console.WriteLine("""

            Press Enter to return to the menu...
            """);
        Console.ReadLine();
    }

    private static int ReadNumber(
        string prompt, int minimum, int maximum = int.MaxValue, int? defaultValue = null)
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

            Console.WriteLine(maximum == int.MaxValue
                ? $"Enter a whole number of at least {minimum}."
                : $"Enter a number from {minimum} to {maximum}.");
        }
    }

    private static string ReadInput(string prompt)
    {
        Console.Write($"{prompt}: ");
        var input = Console.ReadLine() ?? throw new OperationCanceledException("Console input closed.");
        return input.Trim();
    }
}
