using HiveBot.Channels;
using HiveBot.Listening;
using HiveBot.Speaking;
using HiveBot.Talking;

namespace HiveBot;

public sealed class AgentDoor(Talk talk, IPlaces places, Listener listener, BotWords words, TimeProvider time)
{
    public async Task<string> AskAsync(string question, Agent? elsewhere = null, CancellationToken stop = default)
    {
        ChannelSettings? settings = places.SettingsOf(talk.Place);
        if (settings is not { IsOn: true })
        {
            settings = elsewhere is null ? null : new ChannelSettings(talk.Place.Id, talk.Place.Name, elsewhere.Id, SpeakWay.WhenAsked);
        }

        IRoom? room = await places.RoomOfAsync(talk.Place, stop);
        if (settings is null || room is null)
        {
            return words.NobodyHere;
        }

        CatchingRoom catching = new CatchingRoom(room);
        listener.Hear(new HeardMessage(string.Empty, talk.Place, talk.Person, question, true, time.GetUtcNow()), settings, catching);
        return await catching.Answer.WaitAsync(stop);
    }
}
