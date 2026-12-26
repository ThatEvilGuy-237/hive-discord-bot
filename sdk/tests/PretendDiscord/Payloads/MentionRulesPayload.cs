namespace PretendDiscord.Payloads;

public sealed record MentionRulesPayload(IReadOnlyList<string>? Parse, IReadOnlyList<string>? Roles, IReadOnlyList<string>? Users, bool? RepliedUser);
