namespace PretendDiscord.Payloads;

public sealed record RoomPayload(
    string Id,
    int Type,
    string? GuildId = null,
    string? Name = null,
    int Position = 0,
    string? ParentId = null,
    IReadOnlyList<OverwritePayload>? PermissionOverwrites = null,
    string? OwnerId = null,
    ThreadPayload? ThreadMetadata = null);
