using PartyCards.Startup;

namespace PartyCards.Tests.Startup;

[Collection("Console selection")]
public class StartupMenuTests
{
    [Theory]
    [InlineData("11\n10\n", 10, 0)]
    [InlineData("1\n10\n9\n", 1, 9)]
    [InlineData("9\n2\n1\n", 9, 1)]
    [InlineData("\n\n", 1, 3)]
    [InlineData("2\n1\n\n", 2, 2)]
    public void HostCountsStayWithinTheCombinedLimit(string input, int humans, int bots)
    {
        var original = Console.In;
        using var reader = new StringReader(input);
        try
        {
            Console.SetIn(reader);
            var humanCount = StartupMenu.ReadHumanCount();

            Assert.Equal(humans, humanCount);
            Assert.Equal(bots, StartupMenu.ReadBotCount(humanCount));
        }
        finally
        {
            Console.SetIn(original);
        }
    }

    [Fact]
    public void SimulationRejectsExcessBotsAndKeepsTheDefault()
    {
        var original = Console.In;
        using var reader = new StringReader("100\n\n");
        try
        {
            Console.SetIn(reader);
            Assert.Equal(4, StartupMenu.ReadBotCount(humanCount: 0));
        }
        finally
        {
            Console.SetIn(original);
        }
    }
}
