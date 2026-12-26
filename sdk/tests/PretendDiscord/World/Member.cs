using System.Text.Json.Nodes;

namespace PretendDiscord.World;

public sealed record Member(string Id, string Name, bool IsBot = false, bool ManagesTheServer = false)
{
    public List<string> Roles { get; } = [];

    public JsonObject User => new JsonObject
    {
        ["id"] = Id,
        ["username"] = IsBot ? Name : Name.ToLowerInvariant().Replace(' ', '-'),
        ["global_name"] = IsBot ? null : Name,
        ["discriminator"] = IsBot ? "4821" : "0",
        ["avatar"] = null,
        ["bot"] = IsBot,
        ["public_flags"] = 0,
    };

    public JsonObject Describe(bool withUser)
    {
        JsonObject member = new JsonObject
        {
            ["nick"] = null,
            ["avatar"] = null,
            ["roles"] = new JsonArray([.. Roles.Select((string role) => JsonValue.Create(role))]),
            ["joined_at"] = "2026-01-04T10:00:00+00:00",
            ["deaf"] = false,
            ["mute"] = false,
            ["flags"] = 0,
            ["pending"] = false,
        };
        if (withUser)
        {
            member["user"] = User;
        }

        return member;
    }
}
