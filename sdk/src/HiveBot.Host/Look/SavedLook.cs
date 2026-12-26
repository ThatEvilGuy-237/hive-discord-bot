namespace HiveBot.Host.Look;

public sealed record SavedLook(Design Design, string Made, IReadOnlyDictionary<string, string> Tokens);
