using HiveBot.Channels;
using HiveBot.Host.Live;
using HiveBot.Ids;
using HiveBot.Questions;
using HiveBot.Speaking;

namespace HiveBot.Host.Practice;

public sealed class PracticeRoom(LiveUpdates live) : IRoom
{
    private const string Name = "practice";
    private const int MostLines = 200;

    private readonly Lock gate = new Lock();
    private readonly List<PracticeLine> lines = [];
    private int typing;
    private int lastNumber;

    public static Place Place { get; } = new Place(new PlaceId(Name), Name, PlaceKind.Practice) with { HeardBy = [Name] };

    public ChannelSettings? Settings { get; private set; }

    public PracticeView Show()
    {
        IReadOnlyList<string> people = [.. PracticePeople.People.Select((Person person) => person.Name)];
        lock (gate)
        {
            SpeakWay way = Settings?.Way ?? SpeakWay.WhenAsked;
            return new PracticeView(Settings?.Agent, way, people, [.. lines], typing > 0);
        }
    }

    public void Begin(AgentId agent, SpeakWay way)
    {
        lock (gate)
        {
            Settings = ChannelSettings.Begin(Place.Id, Name, agent) with { Way = way, ListensAlong = true };
            lines.Clear();
        }

        live.Tell(LiveNews.Practice);
    }

    public void Add(PracticeLine line)
    {
        lock (gate)
        {
            lastNumber += 1;
            lines.Add(line with { Number = lastNumber });
            lines.RemoveRange(0, Math.Max(0, lines.Count - MostLines));
        }

        live.Tell(LiveNews.Practice);
    }

    public IDisposable ShowTyping()
    {
        return new Typing(this);
    }

    public Task SayAsync(Speech speech, CancellationToken stop)
    {
        Add(new PracticeLine(speech.Agent.Text, speech.Text) with { IsAgent = true });
        return Task.CompletedTask;
    }

    public Task<MessageId> AskAsync(OpenQuestion question, CancellationToken stop)
    {
        PracticeQuestion shown = new PracticeQuestion(question.Id, question.IsYesOrNo, question.Choices, null);
        Add(new PracticeLine(question.Agent.Text, question.Text) with { IsAgent = true, Question = shown });
        return Task.FromResult(new MessageId(question.Id.ToString("N")));
    }

    public Task CloseAsync(OpenQuestion question, string outcome, CancellationToken stop)
    {
        lock (gate)
        {
            int at = lines.FindIndex((PracticeLine line) => line.Question?.Id == question.Id);
            if (at >= 0)
            {
                lines[at] = lines[at].Answered(outcome);
            }
        }

        live.Tell(LiveNews.Practice);
        return Task.CompletedTask;
    }

    private void ChangeTyping(int change)
    {
        Interlocked.Add(ref typing, change);
        live.Tell(LiveNews.Practice);
    }

    private sealed class Typing : IDisposable
    {
        private readonly PracticeRoom room;

        public Typing(PracticeRoom room)
        {
            this.room = room;
            room.ChangeTyping(1);
        }

        public void Dispose()
        {
            room.ChangeTyping(-1);
        }
    }
}
