using System.Text.Json.Nodes;

namespace PretendDiscord.World;

public sealed record Room(string Id, string Name, int Type, string? Group = null, bool IsClosed = false, string? Parent = null)
{
    public const int Text = 0;
    public const int Private = 1;
    public const int Category = 4;
    public const int PublicThread = 11;

    private const string ViewChannel = "1024";

    public JsonObject Describe(string server, string owner, int position)
    {
        JsonObject room = new JsonObject
        {
            ["id"] = Id,
            ["guild_id"] = server,
            ["name"] = Name,
            ["type"] = Type,
            ["position"] = position,
            ["parent_id"] = Parent ?? Group,
            ["topic"] = null,
            ["nsfw"] = false,
            ["rate_limit_per_user"] = 0,
            ["last_message_id"] = null,
            ["permission_overwrites"] = new JsonArray(),
        };
        if (IsClosed)
        {
            JsonArray closed = room["permission_overwrites"]!.AsArray();
            closed.Add((JsonNode)new JsonObject { ["id"] = server, ["type"] = 0, ["allow"] = "0", ["deny"] = ViewChannel });
            closed.Add((JsonNode)new JsonObject { ["id"] = owner, ["type"] = 1, ["allow"] = "274878024704", ["deny"] = "0" });
        }

        if (Type == PublicThread)
        {
            room["owner_id"] = owner;
            room["message_count"] = 1;
            room["member_count"] = 1;
            room["thread_metadata"] = new JsonObject { ["archived"] = false, ["auto_archive_duration"] = 1440, ["archive_timestamp"] = "2026-12-01T10:00:00+00:00", ["locked"] = false };
        }

        return room;
    }
}
