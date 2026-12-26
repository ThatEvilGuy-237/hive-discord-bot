namespace PretendDiscord.World;

public sealed class Hook(string id, string room, string name, bool hasPicture)
{
    public string Id { get; } = id;

    public string Room { get; } = room;

    public string Name { get; } = name;

    public string Token { get; } = $"hook-token-{id}";

    public bool HasPicture { get; set; } = hasPicture;
}
