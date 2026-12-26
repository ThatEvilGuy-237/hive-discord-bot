namespace PretendDiscord.Payloads;

public sealed record SaidPayload(string? Content, ReferencePayload? MessageReference, IReadOnlyList<RowPayload>? Components, MentionRulesPayload? AllowedMentions, int? Flags);
