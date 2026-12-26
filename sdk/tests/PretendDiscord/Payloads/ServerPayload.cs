using System.Text.Json.Serialization;

namespace PretendDiscord.Payloads;

public sealed record ServerPayload(
    string Id,
    string Name,
    string OwnerId,
    int MemberCount,
    IReadOnlyList<RolePayload> Roles,
    IReadOnlyList<RoomPayload> Channels,
    IReadOnlyList<RoomPayload> Threads,
    IReadOnlyList<MemberPayload> Members)
{
    public int AfkTimeout { get; } = 300;

    public int VerificationLevel { get; } = 1;

    public int DefaultMessageNotifications { get; } = 1;

    public int ExplicitContentFilter { get; }

    public int MfaLevel { get; }

    public int SystemChannelFlags { get; }

    public int PremiumTier { get; }

    public string PreferredLocale { get; } = "en-US";

    public int NsfwLevel { get; }

    public bool PremiumProgressBarEnabled { get; }

    public string JoinedAt { get; } = "2026-12-01T10:00:00+00:00";

    public bool Large { get; }

    public bool Unavailable { get; }

    public IReadOnlyList<string> Emojis { get; } = [];

    public IReadOnlyList<string> Features { get; } = [];

    public IReadOnlyList<string> Stickers { get; } = [];

    public IReadOnlyList<string> VoiceStates { get; } = [];

    public IReadOnlyList<string> Presences { get; } = [];

    public IReadOnlyList<string> StageInstances { get; } = [];

    [JsonPropertyName("guild_scheduled_events")]
    public IReadOnlyList<string> Events { get; } = [];
}
