namespace PretendDiscord.Payloads;

public sealed record HookPayload(string Id, int Type, string GuildId, string ChannelId, string Name, string Token, string ApplicationId, UserPayload User);
