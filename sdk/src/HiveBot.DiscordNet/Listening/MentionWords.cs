using System.Text.RegularExpressions;
using Discord;
using Discord.WebSocket;

namespace HiveBot.DiscordNet.Listening;

public sealed partial class MentionWords(ulong me, SocketGuild? server, IEnumerable<IUser> named)
{
    public static bool Names(SocketMessage message, ulong bot)
    {
        bool asPerson = message.MentionedUsers.Any((SocketUser user) => user.Id == bot);
        bool asRole = message.MentionedRoles.Any((SocketRole role) => role.Tags?.BotId == bot);
        return asPerson || asRole;
    }

    public string Read(string text)
    {
        string plain = Person().Replace(text, NamePerson);
        plain = Role().Replace(plain, NameRole);
        plain = Channel().Replace(plain, NameChannel);
        plain = Picture().Replace(plain, ":${name}:");
        return Gaps().Replace(plain, " ").Trim();
    }

    private static ulong IdOf(Match mention)
    {
        return ulong.Parse(mention.Groups["id"].Value);
    }

    private string NamePerson(Match mention)
    {
        ulong id = IdOf(mention);
        if (id == me)
        {
            return string.Empty;
        }

        IUser? person = server?.GetUser(id) ?? named.FirstOrDefault((IUser user) => user.Id == id);
        return person is null ? "@somebody" : $"@{PersonMaker.NameOf(person)}";
    }

    private string NameRole(Match mention)
    {
        SocketRole? role = server?.GetRole(IdOf(mention));
        if (role is null)
        {
            return "@a role";
        }

        return role.Tags?.BotId == me ? string.Empty : $"@{role.Name}";
    }

    private string NameChannel(Match mention)
    {
        SocketGuildChannel? channel = server?.GetChannel(IdOf(mention));
        return channel is null ? "#a channel" : $"#{channel.Name}";
    }

    [GeneratedRegex("<@!?(?<id>[0-9]{1,20})>")]
    private static partial Regex Person();

    [GeneratedRegex("<@&(?<id>[0-9]{1,20})>")]
    private static partial Regex Role();

    [GeneratedRegex("<#(?<id>[0-9]{1,20})>")]
    private static partial Regex Channel();

    [GeneratedRegex("<a?:(?<name>[A-Za-z0-9_]{1,32}):[0-9]{1,20}>")]
    private static partial Regex Picture();

    [GeneratedRegex(" {2,}")]
    private static partial Regex Gaps();
}
