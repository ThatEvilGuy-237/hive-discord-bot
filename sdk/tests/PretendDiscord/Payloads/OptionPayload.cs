namespace PretendDiscord.Payloads;

public sealed record OptionPayload(string Name, int Type, object? Value = null, string? Description = null, bool? Required = null);
