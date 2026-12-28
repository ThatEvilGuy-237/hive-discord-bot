using System.Collections.Concurrent;
using Discord;

namespace HiveBot.DiscordNet.Messages;

public sealed class KnownPeople
{
    private readonly ConcurrentDictionary<ulong, ConcurrentDictionary<ulong, KnownPerson>> servers = [];

    public void Remember(IChannel channel, IUser user)
    {
        if (user.IsBot || user.IsWebhook)
        {
            return;
        }

        KnownPerson person = new KnownPerson(user.Id, PersonMaker.NameOf(user), user.Username);
        PeopleOf(channel)[user.Id] = person;
    }

    public FoundName? FindAtStart(IChannel channel, string text)
    {
        IEnumerable<FoundName> all = PeopleOf(channel).Values.Select((KnownPerson person) => Find(person, text)).OfType<FoundName>();
        IGrouping<int, FoundName>? longest = all.GroupBy((FoundName found) => found.Length).MaxBy((IGrouping<int, FoundName> same) => same.Key);
        return longest?.Count() == 1 ? longest.Single() : null;
    }

    private static FoundName? Find(KnownPerson person, string text)
    {
        if (IsAtStart(person.Name, text))
        {
            return new FoundName(person.Id, person.Name.Length);
        }

        return IsAtStart(person.Username, text) ? new FoundName(person.Id, person.Username.Length) : null;
    }

    private static bool IsAtStart(string name, string text)
    {
        if (!text.StartsWith(name, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return text.Length == name.Length || !char.IsLetterOrDigit(text[name.Length]);
    }

    private ConcurrentDictionary<ulong, KnownPerson> PeopleOf(IChannel channel)
    {
        ulong server = channel is IGuildChannel open ? open.GuildId : channel.Id;
        return servers.GetOrAdd(server, (ulong _) => new ConcurrentDictionary<ulong, KnownPerson>());
    }
}
