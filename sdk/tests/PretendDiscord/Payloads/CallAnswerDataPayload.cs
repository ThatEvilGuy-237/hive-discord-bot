namespace PretendDiscord.Payloads;

public sealed record CallAnswerDataPayload(string? Content, int? Flags, string? CustomId, string? Title);
