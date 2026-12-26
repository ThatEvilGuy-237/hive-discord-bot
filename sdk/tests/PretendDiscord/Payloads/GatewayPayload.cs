namespace PretendDiscord.Payloads;

public sealed record GatewayPayload(string Url, int Shards, SessionLimitPayload SessionStartLimit);
