namespace PartyCards.GamePresentation;

internal static class ConsoleInput
{
    // Console.ReadLine cannot be cancelled. Hand an unfinished read back to
    // the menu so it never competes with a second reader for the next line.
    private static Task<string?>? _pending;

    public static async Task<string?> ReadLineAsync(CancellationToken cancellationToken)
    {
        _pending ??= Task.Run(Console.ReadLine);
        try
        {
            return await _pending.WaitAsync(cancellationToken);
        }
        finally
        {
            if (_pending.IsCompleted)
                _pending = null;
        }
    }

    public static string? ReadLine()
    {
        var pending = _pending;
        _pending = null;
        return pending is null ? Console.ReadLine() : pending.GetAwaiter().GetResult();
    }
}
