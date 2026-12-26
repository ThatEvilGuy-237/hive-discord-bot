using System.Text.Json.Nodes;

namespace PretendDiscord.World;

public sealed record Server(string Id, string Name)
{
    private const string UsualRights = "1071698660929";

    public List<Room> Rooms { get; } = [];

    public List<Member> Members { get; } = [];

    public Dictionary<string, string> Roles { get; } = [];

    public string BotRole { get; } = Ids.Next();

    public string EverybodysRights { get; set; } = UsualRights;

    public JsonObject Describe(Member bot)
    {
        JsonArray roles = [Role(Id, "@everyone", 0, EverybodysRights), Role(BotRole, bot.Name, 1, "536939520", bot.Id)];
        int height = 2;
        foreach ((string id, string name) in Roles)
        {
            roles.Add((JsonNode)Role(id, name, height++, EverybodysRights));
        }

        JsonArray rooms = [];
        JsonArray threads = [];
        foreach (Room room in Rooms)
        {
            (room.Type == Room.PublicThread ? threads : rooms).Add((JsonNode)room.Describe(Id, bot.Id, rooms.Count));
        }

        JsonObject me = bot.Describe(true);
        me["roles"] = new JsonArray(BotRole);
        return new JsonObject
        {
            ["id"] = Id,
            ["name"] = Name,
            ["icon"] = null,
            ["owner_id"] = Members.FirstOrDefault((Member one) => one.ManagesTheServer)?.Id ?? bot.Id,
            ["afk_timeout"] = 300,
            ["verification_level"] = 1,
            ["default_message_notifications"] = 1,
            ["explicit_content_filter"] = 0,
            ["mfa_level"] = 0,
            ["system_channel_flags"] = 0,
            ["premium_tier"] = 0,
            ["preferred_locale"] = "en-US",
            ["nsfw_level"] = 0,
            ["premium_progress_bar_enabled"] = false,
            ["joined_at"] = "2026-12-01T10:00:00+00:00",
            ["large"] = false,
            ["unavailable"] = false,
            ["member_count"] = Members.Count + 1,
            ["roles"] = roles,
            ["channels"] = rooms,
            ["threads"] = threads,
            ["members"] = new JsonArray(me),
            ["emojis"] = new JsonArray(),
            ["features"] = new JsonArray(),
            ["stickers"] = new JsonArray(),
            ["voice_states"] = new JsonArray(),
            ["presences"] = new JsonArray(),
            ["stage_instances"] = new JsonArray(),
            ["guild_scheduled_events"] = new JsonArray(),
        };
    }

    private static JsonObject Role(string id, string name, int position, string rights, string? bot = null)
    {
        JsonObject role = new JsonObject
        {
            ["id"] = id,
            ["name"] = name,
            ["color"] = 0,
            ["colors"] = new JsonObject { ["primary_color"] = 0 },
            ["hoist"] = false,
            ["position"] = position,
            ["permissions"] = rights,
            ["managed"] = bot is not null,
            ["mentionable"] = false,
            ["flags"] = 0,
        };
        if (bot is not null)
        {
            role["tags"] = new JsonObject { ["bot_id"] = bot };
        }

        return role;
    }
}
