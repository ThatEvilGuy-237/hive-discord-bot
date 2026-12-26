namespace PretendDiscord.Payloads;

public sealed record UserPayload(string Id, string Username, string? GlobalName, string Discriminator, bool Bot);
