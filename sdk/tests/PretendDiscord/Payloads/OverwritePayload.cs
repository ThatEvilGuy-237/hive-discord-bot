namespace PretendDiscord.Payloads;

public sealed record OverwritePayload(string Id, int Type, string Allow, string Deny);
