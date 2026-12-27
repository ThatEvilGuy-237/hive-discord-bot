using Hive.Client;
using HiveBot.Channels;
using HiveBot.Hive;
using HiveBot.Host.Panel;
using HiveBot.Ids;
using HiveBot.Listening;
using HiveBot.Speaking;

namespace HiveBot.Host.Practice;

public sealed class PracticeSession(
    PracticeRoom room,
    PracticeCommands commands,
    PlaceWorkers workers,
    Listener listener,
    IHive hive,
    TimeProvider time)
{
    public void Begin(AgentId agent, SpeakWay way)
    {
        workers.Of(PracticeRoom.Place).StartOver();
        room.Begin(agent, way);
    }

    public async Task StartOverAsync(CancellationToken stop)
    {
        ChannelSettings? settings = room.Settings;
        if (settings is null)
        {
            return;
        }

        Begin(settings.Agent, settings.Way);
        await TryForgettingEverybodyAsync(settings.Agent, stop);
    }

    public void Say(string name, string text, bool isForTheAgent)
    {
        Person person = PracticePeople.Get(name);
        string words = text.Trim();
        if (words.Length is 0 or > DiscordLimits.Message)
        {
            throw new PanelRefusedException($"Write 1 to {DiscordLimits.Message} characters.");
        }

        bool isCommand = commands.TryStarting(person, words);
        if (!isCommand)
        {
            SayAloud(person, words, isForTheAgent);
        }
    }

    private void SayAloud(Person person, string words, bool isForTheAgent)
    {
        ChannelSettings settings = room.Settings ?? throw new PanelRefusedException("Choose an agent first.");
        HeardMessage message = new HeardMessage(PracticeRoom.Place, person, words, isForTheAgent, time.GetUtcNow());
        room.Add(new PracticeLine(person.Name, words));
        listener.Hear(message, settings, room);
    }

    private async Task TryForgettingEverybodyAsync(AgentId agent, CancellationToken stop)
    {
        try
        {
            foreach (Person person in PracticePeople.People)
            {
                await hive.ForgetAsync(agent, person.Id, stop);
            }
        }
        catch (HiveRefusedException)
        {
        }
    }
}
