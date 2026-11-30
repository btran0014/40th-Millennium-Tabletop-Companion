using System.Text.RegularExpressions;

public static class DiceNotationParser
{
    private static readonly Regex DiceRegex = new(@"^(?:(\d*)D(\d+))?(?:\+(\d+))?$|^(\d+)$", RegexOptions.IgnoreCase);

    // Returns expected average for theoretical probability math (e.g., "2D6+1" -> 8.0, "4" -> 4.0)
    public static double GetExpectedValue(string notation)
    {
        var trimmed = notation.Trim();
        if (int.TryParse(trimmed, out int flat)) return flat;

        var match = DiceRegex.Match(trimmed);
        if (!match.Success) throw new FormatException($"Invalid dice notation: {notation}");

        int count = string.IsNullOrEmpty(match.Groups[1].Value) ? 1 : int.Parse(match.Groups[1].Value);
        int sides = int.Parse(match.Groups[2].Value);
        int bonus = string.IsNullOrEmpty(match.Groups[3].Value) ? 0 : int.Parse(match.Groups[3].Value);

        return count * ((sides + 1) / 2.0) + bonus;
    }

    // Rolls actual dice for the interactive dice roller (e.g., "2D6" -> rolls two 6-sided dice)
    public static int Roll(string notation, Random rng)
    {
        var trimmed = notation.Trim();
        if (int.TryParse(trimmed, out int flat)) return flat;

        var match = DiceRegex.Match(trimmed);
        if (!match.Success) throw new FormatException($"Invalid dice notation: {notation}");

        int count = string.IsNullOrEmpty(match.Groups[1].Value) ? 1 : int.Parse(match.Groups[1].Value);
        int sides = int.Parse(match.Groups[2].Value);
        int bonus = string.IsNullOrEmpty(match.Groups[3].Value) ? 0 : int.Parse(match.Groups[3].Value);

        int total = bonus;
        for (int i = 0; i < count; i++)
        {
            total += rng.Next(1, sides + 1);
        }
        return total;
    }
}