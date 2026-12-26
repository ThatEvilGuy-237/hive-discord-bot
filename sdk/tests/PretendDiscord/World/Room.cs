using PretendDiscord.Payloads;

namespace PretendDiscord.World;

public sealed record Room(string Id, string Name, int Type, string? Group = null, bool IsClosed = false, string? Parent = null)
{
    public const int Text = 0;
    public const int Private = 1;
    public const int Category = 4;
    public const int PublicThread = 11;

    private const string ViewChannel = "1024";
    private const string BotRights = "274878024704";
    private const string LongAgo = "2026-12-01T10:00:00+00:00";

    public RoomPayload Describe(string server, string bot, int position)
    {
        IReadOnlyList<OverwritePayload> rights = IsClosed ? [new OverwritePayload(server, 0, "0", ViewChannel), new OverwritePayload(bot, 1, BotRights, "0")] : [];
        ThreadPayload? thread = Type == PublicThread ? new ThreadPayload(false, 1440, LongAgo, false) : null;
        return new RoomPayload(Id, Type, server, Name, position, Parent ?? Group, rights, thread is null ? null : bot, thread);
    }
}
