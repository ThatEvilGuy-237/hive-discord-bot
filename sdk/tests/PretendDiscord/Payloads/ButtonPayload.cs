namespace PretendDiscord.Payloads;

public sealed record ButtonPayload(int Type, string? CustomId = null, string? Label = null, int? Style = null, int? Id = null, string? Value = null);
