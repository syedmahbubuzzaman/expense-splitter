using System.Globalization;

namespace ExpenseSplitter;

public static class Program
{
    private const string Usage = "Usage: dotnet run -- <total> <people> [tipPercent]";

    public static int Main(string[] args)
    {
        var tipPercent = 0m;
        if (args.Length is < 2 or > 3
            || !TryParseMoney(args[0], out var bill)
            || !int.TryParse(args[1], NumberStyles.None, CultureInfo.InvariantCulture, out var people)
            || people < 1
            || (args.Length == 3 && !TryParsePercent(args[2], out tipPercent)))
        {
            Console.Error.WriteLine(Usage);
            return 1;
        }

        var total = AddTip(bill, tipPercent);
        if (tipPercent > 0)
        {
            Console.WriteLine($"Total with tip: {Format(total)}");
        }

        var shares = SplitEvenly(total, people);
        for (var i = 0; i < shares.Count; i++)
        {
            Console.WriteLine($"Person {i + 1}: {Format(shares[i])}");
        }

        return 0;
    }

    /// <summary>
    /// Adds a percentage tip to the bill and rounds the result to the nearest cent.
    /// </summary>
    public static decimal AddTip(decimal bill, decimal tipPercent)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(bill);
        ArgumentOutOfRangeException.ThrowIfNegative(tipPercent);

        return decimal.Round(bill * (1 + tipPercent / 100), 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Splits an amount into shares that differ by at most one cent
    /// and always add up to the original amount.
    /// </summary>
    public static IReadOnlyList<decimal> SplitEvenly(decimal amount, int people)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        ArgumentOutOfRangeException.ThrowIfLessThan(people, 1);

        var baseShare = Math.Floor(amount * 100 / people) / 100;
        var leftoverCents = (int)((amount - baseShare * people) * 100);

        return Enumerable.Range(0, people)
            .Select(i => i < leftoverCents ? baseShare + 0.01m : baseShare)
            .ToList();
    }

    private static bool TryParseMoney(string text, out decimal value) =>
        decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value)
        && value <= 1_000_000m
        && decimal.Round(value, 2) == value;

    private static bool TryParsePercent(string text, out decimal value) =>
        decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value)
        && value <= 100m;

    private static string Format(decimal value) =>
        value.ToString("0.00", CultureInfo.InvariantCulture);
}
