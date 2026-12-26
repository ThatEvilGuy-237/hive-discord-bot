using PretendDiscord.Payloads;

namespace PretendDiscord.World;

public sealed class Hook(string id, string room, string name, bool hasPicture)
{
    public string Id { get; } = id;

    public string Room { get; } = room;

    public string Name { get; } = name;

    public string Token { get; } = $"hook-token-{id}";

    public bool HasPicture { get; set; } = hasPicture;

    public HookPayload Describe(Town town)
    {
        return new HookPayload(Id, 1, town.FindServerOf(Room).Id, Room, Name, Token, town.Bot.Id, town.Bot.User);
    }
}
