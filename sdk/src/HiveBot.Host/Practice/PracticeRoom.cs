using HiveBot.Channels;
using HiveBot.Host.Live;
using HiveBot.Questions;
using HiveBot.Speaking;

namespace HiveBot.Host.Practice;

public sealed class PracticeRoom(LiveLine live) : IRoom
{
    private const int LinesAtMost = 200;

    private readonly Lock gate = new Lock();
    private readonly List<PracticeLine> lines = [];
    private int typing;
    private int last;

    public static Place Place { get; } = new Place("practice", "practice", PlaceKind.Practice) with { HeardBy = ["practice"] };

    public static IReadOnlyList<Person> People { get; } = [new Person("practice-mira", "Mira"), new Person("practice-jeff", "Jeff"), new Person("practice-kofi", "Kofi")];

    public ChannelSettings? Settings { get; private set; }

    public PracticeView Show()
    {
        lock (gate)
        {
            return new PracticeView(Settings?.Agent, Settings?.Way ?? SpeakWay.WhenAsked, [.. People.Select((Person one) => one.Name)], [.. lines], typing > 0);
        }
    }

    public void Begin(string agent, SpeakWay way)
    {
        lock (gate)
        {
            ChannelSettings fresh = new ChannelSettings(Place.Id, Place.Name, agent, way);
            Settings = fresh with { ListensAlong = true };
            lines.Clear();
        }

        live.Tell(LiveLine.Practice);
    }

    public void Add(string name, string text, bool isAgent, bool isOnlyForYou = false, PracticeQuestion? question = null)
    {
        lock (gate)
        {
            lines.Add(new PracticeLine(++last, name, isAgent, text) with { IsOnlyForYou = isOnlyForYou, Question = question });
            lines.RemoveRange(0, Math.Max(0, lines.Count - LinesAtMost));
        }

        live.Tell(LiveLine.Practice);
    }

    public IDisposable ShowTyping()
    {
        return new Typing(this);
    }

    public Task SayAsync(Speech speech, CancellationToken stop)
    {
        Add(speech.Agent, speech.Text, true);
        return Task.CompletedTask;
    }

    public Task<string> AskAsync(OpenQuestion question, CancellationToken stop)
    {
        Add(question.Agent, question.Text, true, false, new PracticeQuestion(question.Id, question.IsYesOrNo, question.Choices, null));
        return Task.FromResult(question.Id.ToString("N"));
    }

    public Task CloseAsync(OpenQuestion question, string outcome, CancellationToken stop)
    {
        lock (gate)
        {
            int at = lines.FindIndex((PracticeLine line) => line.Question?.Id == question.Id);
            if (at >= 0)
            {
                lines[at] = lines[at] with { Question = lines[at].Question! with { Outcome = outcome } };
            }
        }

        live.Tell(LiveLine.Practice);
        return Task.CompletedTask;
    }

    private void Type(int change)
    {
        Interlocked.Add(ref typing, change);
        live.Tell(LiveLine.Practice);
    }

    private sealed class Typing : IDisposable
    {
        private readonly PracticeRoom room;

        public Typing(PracticeRoom room)
        {
            this.room = room;
            room.Type(1);
        }

        public void Dispose()
        {
            room.Type(-1);
        }
    }
}
