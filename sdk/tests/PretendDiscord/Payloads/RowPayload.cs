namespace PretendDiscord.Payloads;

public sealed record RowPayload(int Type, IReadOnlyList<ButtonPayload> Components, int? Id = null);
