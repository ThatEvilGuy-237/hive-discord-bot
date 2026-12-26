using HiveBot.Channels;
using HiveBot.Hive;
using HiveBot.Talking;
using HiveBot.Texts;

namespace HiveBot.Commands.Standard;

public sealed class AboutCommand(Talk talk, IPlaces places, KnownAgents agents, BotWords words)
{
    [Command("about", "Who answers here, and what happens with what you write", OnlyForYou = true)]
    public string About()
    {
        ChannelSettings? settings = places.SettingsOf(talk.Place);
        if (settings is null || !settings.IsOn)
        {
            return TextFiles.Read("about-nobody");
        }

        string text = TextFiles.Read("about")
            .Fill("agent", agents.NameOf(settings.Agent))
            .Fill("hive", agents.Host)
            .Fill("when", SayWhenItSpeaks(settings))
            .Fill("listens", SayWhetherItListens(settings))
            .Fill("remembers", SayWhatItRemembers(settings));
        return WithoutSpacesAtTheEnd(text);
    }

    private static string WithoutSpacesAtTheEnd(string text)
    {
        return text.Replace(" \n", "\n", StringComparison.Ordinal).Trim();
    }

    private string SayWhenItSpeaks(ChannelSettings settings)
    {
        if (talk.Place.IsPrivate)
        {
            return words.AboutAlways;
        }

        return settings.Way switch
        {
            SpeakWay.Always => words.AboutAlways,
            SpeakWay.SomethingToAdd => words.AboutSomethingToAdd,
            _ => words.AboutWhenAsked,
        };
    }

    private string SayWhetherItListens(ChannelSettings settings)
    {
        if (talk.Place.IsPrivate)
        {
            return string.Empty;
        }

        return settings.Hears ? words.AboutListens : words.AboutDoesNotListen;
    }

    private string SayWhatItRemembers(ChannelSettings settings)
    {
        return agents.KnowsPeople(settings.Agent) ? words.AboutRemembers : string.Empty;
    }
}
