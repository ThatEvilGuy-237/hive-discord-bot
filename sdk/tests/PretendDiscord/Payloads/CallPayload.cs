namespace PretendDiscord.Payloads;

public sealed record CallPayload(
    string Id,
    string ApplicationId,
    int Type,
    string Token,
    string ChannelId,
    RoomPayload Channel,
    CallDataPayload Data,
    string? GuildId = null,
    MemberPayload? Member = null,
    UserPayload? User = null,
    MessagePayload? Message = null)
{
    public int Version { get; } = 1;

    public string Locale { get; } = "en-US";

    public string GuildLocale { get; } = "en-US";

    public IReadOnlyList<string> Entitlements { get; } = [];

    public IReadOnlyDictionary<string, string> AuthorizingIntegrationOwners { get; } = new Dictionary<string, string>();

    public string AppPermissions { get; } = "0";
}
