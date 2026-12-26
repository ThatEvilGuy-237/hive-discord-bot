namespace PretendDiscord.Payloads;

public sealed record ApplicationPayload(string Id, int Flags, string? Name = null, string? Description = null, string? VerifyKey = null, bool BotPublic = true, bool BotRequireCodeGrant = false, UserPayload? Owner = null);
