using Hive.Contracts.Agents;
using HiveBot.Channels;
using HiveBot.Hive;
using HiveBot.Listening;
using HiveBot.Talking;
using HiveBot.Texts;

namespace HiveBot.Commands;

public sealed class StandardCommands(Talk talk, IPlaces places, ChannelBook channels, IHive hive, KnownAgents agents, LeftOutBook leftOut, BotWords words)
{
    [Command("about", "Who answers here, and what happens with what you write", OnlyForYou = true)]
    public CommandAnswer About()
    {
        ChannelSettings? settings = places.SettingsOf(talk.Place);
        if (settings is not { IsOn: true })
        {
            return CommandAnswer.OnlyForYou(TextFiles.Read("about-nobody"));
        }

        string when = settings.Way switch
        {
            SpeakWay.Always => words.AboutAlways,
            SpeakWay.SomethingToAdd => words.AboutSomethingToAdd,
            _ => talk.Place.IsPrivate ? words.AboutAlways : words.AboutWhenAsked,
        };
        string listens = talk.Place.IsPrivate ? string.Empty : settings.Hears ? words.AboutListens : words.AboutDoesNotListen;
        string text = TextFiles.Read("about")
            .Replace("{agent}", agents.NameOf(settings.Agent), StringComparison.Ordinal)
            .Replace("{when}", when, StringComparison.Ordinal)
            .Replace("{listens}", listens, StringComparison.Ordinal)
            .Replace("{hive}", agents.Host, StringComparison.Ordinal)
            .Replace("{remembers}", agents.KnowsPeople(settings.Agent) ? words.AboutRemembers : string.Empty, StringComparison.Ordinal);
        return CommandAnswer.OnlyForYou(text.Replace(" \n", "\n", StringComparison.Ordinal).Trim());
    }

    [Command("forget-me", "Forget everything about me, and stop listening to me", OnlyForYou = true)]
    public async Task<CommandAnswer> ForgetMe(CancellationToken stop)
    {
        await leftOut.AddAsync(talk.Person.Id, stop);
        IEnumerable<string> known = agents.All.Select((AgentView one) => one.Name);
        foreach (string agent in channels.All.Select((ChannelSettings one) => one.Agent).Union(known))
        {
            await hive.ForgetAsync(agent, talk.Person.Id, stop);
        }

        return CommandAnswer.OnlyForYou(words.Forgotten);
    }

    [Command("listen-again", "You may hear me again when I talk to others", OnlyForYou = true)]
    public async Task<CommandAnswer> ListenAgain(CancellationToken stop)
    {
        await leftOut.RemoveAsync(talk.Person.Id, stop);
        return CommandAnswer.OnlyForYou(words.ListensAgain);
    }
}
