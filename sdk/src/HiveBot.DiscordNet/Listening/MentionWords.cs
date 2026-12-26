using System.Text.RegularExpressions;
using Discord;
using Discord.WebSocket;

namespace HiveBot.DiscordNet.Listening;

public static partial class MentionWords
{
    public static string Read(string text, ulong me, SocketGuild? server, IEnumerable<IUser> named)
    {
        string plain = Person().Replace(text, (Match found) => NameOf(ulong.Parse(found.Groups[1].Value), me, server, named));
        plain = Role().Replace(plain, (Match found) => RoleOf(ulong.Parse(found.Groups[1].Value), me, server));
        plain = Channel().Replace(plain, (Match found) => $"#{server?.GetChannel(ulong.Parse(found.Groups[1].Value))?.Name ?? "a channel"}");
        plain = Picture().Replace(plain, ":$1:");
        return Gaps().Replace(plain, " ").Trim();
    }

    public static bool Names(SocketMessage message, ulong me)
    {
        return message.MentionedUsers.Any((SocketUser user) => user.Id == me) || message.MentionedRoles.Any((SocketRole role) => role.Tags?.BotId == me);
    }

    private static string NameOf(ulong id, ulong me, SocketGuild? server, IEnumerable<IUser> named)
    {
        if (id == me)
        {
            return string.Empty;
        }

        IUser? user = server?.GetUser(id) ?? named.FirstOrDefault((IUser one) => one.Id == id);
        return $"@{(user is null ? "somebody" : PersonMaker.NameOf(user))}";
    }

    private static string RoleOf(ulong id, ulong me, SocketGuild? server)
    {
        SocketRole? role = server?.GetRole(id);
        return role?.Tags?.BotId == me ? string.Empty : $"@{role?.Name ?? "a role"}";
    }

    [GeneratedRegex("<@!?([0-9]{1,20})>")]
    private static partial Regex Person();

    [GeneratedRegex("<@&([0-9]{1,20})>")]
    private static partial Regex Role();

    [GeneratedRegex("<#([0-9]{1,20})>")]
    private static partial Regex Channel();

    [GeneratedRegex("<a?:([A-Za-z0-9_]{1,32}):[0-9]{1,20}>")]
    private static partial Regex Picture();

    [GeneratedRegex(" {2,}")]
    private static partial Regex Gaps();
}
