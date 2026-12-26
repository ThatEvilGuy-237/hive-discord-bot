namespace PretendDiscord.Payloads;

public sealed record CallDataPayload(string? CustomId = null, int? ComponentType = null, IReadOnlyList<RowPayload>? Components = null, string? Id = null, string? Name = null, int? Type = null, IReadOnlyList<OptionPayload>? Options = null);
