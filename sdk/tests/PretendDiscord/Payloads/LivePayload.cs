namespace PretendDiscord.Payloads;

public sealed record LivePayload(int Op, object? D = null, int? S = null, string? T = null);
