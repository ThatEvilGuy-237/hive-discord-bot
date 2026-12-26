namespace PretendDiscord.Payloads;

public sealed record FilePayload(string Id, string Filename, int Size, string Url, string ProxyUrl, string ContentType);
