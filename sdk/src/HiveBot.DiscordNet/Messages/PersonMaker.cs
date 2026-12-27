using Discord;
using HiveBot.Context;
using HiveBot.Ids;

namespace HiveBot.DiscordNet.Messages;

public static class PersonMaker
{
    private const int LongestName = 60;

    public static Person Of(IUser user)
    {
        return new Person(new PersonId(user.Id.ToString()), NameOf(user));
    }

    public static string NameOf(IUser user)
    {
        string?[] names = [(user as IGuildUser)?.DisplayName, user.GlobalName, user.Username];
        string name = names.FirstOrDefault(CanBeRead) ?? user.Username;
        return name.Shorten(LongestName);
    }

    public static Caller CallerOf(IUser user)
    {
        if (user is not IGuildUser member)
        {
            return new Caller(Of(user), false, []);
        }

        IEnumerable<RoleId> roles = member.RoleIds.Select((ulong role) => new RoleId(role.ToString()));
        return new Caller(Of(user), member.GuildPermissions.ManageGuild, [.. roles]);
    }

    private static bool CanBeRead(string? name)
    {
        return name is not null && name.Any(char.IsLetterOrDigit);
    }
}
