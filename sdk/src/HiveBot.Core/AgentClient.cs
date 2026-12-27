using HiveBot.Channels;
using HiveBot.Context;
using HiveBot.Listening;
using HiveBot.Speaking;

namespace HiveBot;

public sealed class AgentClient(Talk talk, IPlaces places, Listener listener, BotWords words, TimeProvider time)
{
    public async Task<string> AskAsync(string question, Agent? elsewhere = null, CancellationToken stop = default)
    {
        ChannelSettings? settings = FindSettings(elsewhere);
        IRoom? room = await places.RoomOfAsync(talk.Place, stop);
        if (settings is null || room is null)
        {
            return words.NobodyHere;
        }

        HeardMessage message = new HeardMessage(string.Empty, talk.Place, talk.Person, question, true, time.GetUtcNow());
        CapturingRoom capturing = new CapturingRoom(room);
        listener.Hear(message, settings, capturing);
        return await capturing.Answer.WaitAsync(stop);
    }

    private ChannelSettings? FindSettings(Agent? elsewhere)
    {
        ChannelSettings? settings = places.SettingsOf(talk.Place);
        if (settings is not null && settings.IsOn)
        {
            return settings;
        }

        return elsewhere is null ? null : ChannelSettings.Begin(talk.Place.Id, talk.Place.Name) with { Agent = elsewhere.Id };
    }
}
