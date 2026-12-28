using System.Text.RegularExpressions;
using Discord;
using Discord.WebSocket;
using HiveBot.DiscordNet.Messages;
using Microsoft.Extensions.Logging;

namespace HiveBot.DiscordNet.Rooms;

public sealed partial class MentionWriter(KnownPeople people, ILogger<MentionWriter> log)
{
    private const string Name = "name";
    private const int MostSearches = 3;
    private const int MostFound = 10;

    public async Task<WrittenText> WriteAsync(string text, IMessageChannel channel, CancellationToken stop)
    {
        await FindStrangersAsync(text, channel, stop);
        List<ulong> named = [];
        string written = NameOrCode().Replace(text, (Match match) => WriteName(match, channel, named));
        return new WrittenText(written, [.. named.Distinct()]);
    }

    private static string FirstWordOf(string name)
    {
        return FirstWord().Match(name).Value;
    }

    private async Task FindStrangersAsync(string text, IMessageChannel channel, CancellationToken stop)
    {
        if (channel is not SocketGuildChannel open)
        {
            return;
        }

        IEnumerable<string> names = NameOrCode().Matches(text).Select((Match match) => match.Groups[Name].Value);
        IEnumerable<string> strangers = names.Where((string name) => name.Length > 0 && people.FindAtStart(channel, name) is null);
        IEnumerable<string> words = strangers.Select(FirstWordOf).Where((string word) => word.Length > 0).Distinct();
        foreach (string word in words.Take(MostSearches).ToList())
        {
            await SearchAsync(open, word, stop);
        }
    }

    private async Task SearchAsync(SocketGuildChannel channel, string word, CancellationToken stop)
    {
        RequestOptions options = new RequestOptions();
        options.CancelToken = stop;
        try
        {
            foreach (IGuildUser user in await channel.Guild.SearchUsersAsync(word, MostFound, options))
            {
                people.Remember(channel, user);
            }
        }
        catch (Exception refused) when (!stop.IsCancellationRequested)
        {
            log.LogWarning(refused, "Discord did not say who {Name} is, so nobody hears that name.", word);
        }
    }

    private string WriteName(Match match, IMessageChannel channel, List<ulong> named)
    {
        string name = match.Groups[Name].Value;
        FoundName? found = name.Length == 0 ? null : people.FindAtStart(channel, name);
        if (found is null)
        {
            return match.Value;
        }

        named.Add(found.Person);
        return $"<@{found.Person}>{name[found.Length..]}";
    }

    [GeneratedRegex(@"```.*?```|`[^`\n]*`|(?<![\w@/<])@(?<name>[^\n@`]{1,60})", RegexOptions.CultureInvariant | RegexOptions.Singleline)]
    private static partial Regex NameOrCode();

    [GeneratedRegex(@"^[\w.-]*\w", RegexOptions.CultureInvariant)]
    private static partial Regex FirstWord();
}
