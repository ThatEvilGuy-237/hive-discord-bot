using HiveBot.Channels;
using HiveBot.Context;
using HiveBot.Hive;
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
            return TextFiles.Read(TextFile.AboutNobody);
        }

        string text = TextFiles.Read(TextFile.About)
            .Fill(Mark.Agent, agents.NameOf(settings.Agent))
            .Fill(Mark.Hive, agents.Host)
            .Fill(Mark.When, SayWhenItSpeaks(settings))
            .Fill(Mark.Listens, SayWhetherItListens(settings))
            .Fill(Mark.Remembers, SayWhatItRemembers(settings));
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
