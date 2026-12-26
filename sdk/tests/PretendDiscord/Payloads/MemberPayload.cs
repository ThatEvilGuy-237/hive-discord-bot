namespace PretendDiscord.Payloads;

public sealed record MemberPayload(IReadOnlyList<string> Roles, string JoinedAt, bool Deaf, bool Mute, int Flags, UserPayload? User, string? Permissions);
