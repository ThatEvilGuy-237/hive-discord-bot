using System.Text.RegularExpressions;

namespace HiveBot.Host.Look;

public sealed partial record SavedLook(Design Design, string Made, IReadOnlyDictionary<string, string> Tokens)
{
    private const int MostTokens = 120;

    public bool IsSafe()
    {
        bool hasColours = Colour().IsMatch(Design.Accent) && Colour().IsMatch(Design.Surface);
        bool hasLetters = Value().IsMatch(Design.Font);
        bool hasTokens = Tokens.Count is > 0 and <= MostTokens;
        return hasColours && hasLetters && hasTokens && Tokens.All(IsSafe);
    }

    public string? ColourOf(string token)
    {
        string? value = Tokens.GetValueOrDefault(token);
        return value is not null && Colour().IsMatch(value) ? value : null;
    }

    private static bool IsSafe(KeyValuePair<string, string> token)
    {
        bool opensAnAddress = token.Value.Contains("url(", StringComparison.OrdinalIgnoreCase);
        return TokenName().IsMatch(token.Key) && Value().IsMatch(token.Value) && !opensAnAddress;
    }

    [GeneratedRegex("^#[0-9a-f]{6}(?:[0-9a-f]{2})?$", RegexOptions.CultureInvariant)]
    private static partial Regex Colour();

    [GeneratedRegex("^--[a-z0-9-]{1,40}$", RegexOptions.CultureInvariant)]
    private static partial Regex TokenName();

    [GeneratedRegex("^[A-Za-z0-9#%(),.'\" -]{1,300}$", RegexOptions.CultureInvariant)]
    private static partial Regex Value();
}
