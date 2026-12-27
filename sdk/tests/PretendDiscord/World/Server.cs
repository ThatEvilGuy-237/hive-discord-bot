using PretendDiscord.Payloads;

namespace PretendDiscord.World;

public sealed record Server(string Id, string Name)
{
    private const string UsualRights = "1071698660929";
    private const string BotRights = "536939520";

    public List<Room> Rooms { get; } = [];

    public List<Member> Members { get; } = [];

    public Dictionary<string, string> Roles { get; } = [];

    public string BotRole { get; } = Ids.Next();

    public ServerPayload Describe(Member bot)
    {
        List<RolePayload> roles = [Role(Id, "@everyone", 0, UsualRights, null), Role(BotRole, bot.Name, 1, BotRights, new RoleTagsPayload(bot.Id))];
        roles.AddRange(Roles.Select((KeyValuePair<string, string> role, int at) => Role(role.Key, role.Value, at + 2, UsualRights, null)));
        IReadOnlyList<RoomPayload> rooms = [.. Rooms.Where((Room room) => room.Type != Room.PublicThread).Select((Room room, int at) => room.Describe(Id, bot.Id, at))];
        IReadOnlyList<RoomPayload> threads = [.. Rooms.Where((Room room) => room.Type == Room.PublicThread).Select((Room room) => room.Describe(Id, bot.Id, 0))];
        string owner = Members.FirstOrDefault((Member member) => member.ManagesTheServer)?.Id ?? bot.Id;
        return new ServerPayload(Id, Name, owner, Members.Count + 1, roles, rooms, threads, [bot.Describe([BotRole])]);
    }

    private static RolePayload Role(string id, string name, int position, string rights, RoleTagsPayload? tags)
    {
        return new RolePayload(id, name, 0, new RoleColorsPayload(0), false, position, rights, tags is not null, false, 0, tags);
    }
}
