using PretendDiscord.World;

namespace PretendDiscord;

public static class MadeUpTown
{
    public static Town Build()
    {
        Town town = new Town();
        Server server = new Server("2000000000000000001", "The Night Shift");
        server.Members.Add(new Member("3000000000000000001", "Mira", false, true));
        server.Members.Add(new Member("3000000000000000002", "Jeff"));
        server.Members.Add(new Member("3000000000000000003", "Kofi"));
        server.Roles["4000000000000000001"] = "Hosts";
        server.Members[2].Roles.Add("4000000000000000001");
        server.Rooms.Add(new Room("5000000000000000001", "Hanging out", Room.Category));
        server.Rooms.Add(new Room("5000000000000000002", "kitchen", Room.Text, "5000000000000000001"));
        server.Rooms.Add(new Room("5000000000000000003", "film-night", Room.Text, "5000000000000000001"));
        server.Rooms.Add(new Room("5000000000000000004", "Behind the scenes", Room.Category));
        server.Rooms.Add(new Room("5000000000000000005", "planning", Room.Text, "5000000000000000004", true));
        server.Rooms.Add(new Room("5000000000000000006", "snacks", Room.PublicThread, null, false, "5000000000000000002"));
        town.Servers.Add(server);
        return town;
    }
}
