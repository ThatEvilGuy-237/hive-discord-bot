using Discord;
using HiveBot.Questions;

namespace HiveBot.DiscordNet.Listening;

public static class PersonMaker
{
    private const int LongestName = 60;

    public static Person Of(IUser user)
    {
        return new Person(user.Id.ToString(), NameOf(user));
    }

    public static string NameOf(IUser user)
    {
        string?[] names = [(user as IGuildUser)?.DisplayName, user.GlobalName, user.Username];
        string name = names.FirstOrDefault((string? one) => one is not null && one.Any(char.IsLetterOrDigit)) ?? user.Username;
        return name.Length <= LongestName ? name : name[..LongestName];
    }

    public static Presser PresserOf(IUser user)
    {
        IGuildUser? member = user as IGuildUser;
        return new Presser(Of(user), member?.GuildPermissions.ManageGuild ?? false, [.. member?.RoleIds.Select((ulong role) => role.ToString()) ?? []]);
    }
}
