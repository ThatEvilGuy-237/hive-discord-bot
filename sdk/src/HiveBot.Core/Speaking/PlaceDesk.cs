using System.Threading.Channels;
using Hive.Client;
using HiveBot.Channels;
using HiveBot.Diaries;
using HiveBot.Hive;
using HiveBot.Listening;
using HiveBot.Questions;

namespace HiveBot.Speaking;

public sealed class PlaceDesk
{
    private const int LinesAtOnce = 100;

    private static readonly TimeSpan AfterTrouble = TimeSpan.FromSeconds(5);

    private readonly Channel<Action> inbox = Channel.CreateUnbounded<Action>();
    private readonly WaitingLines lines = new WaitingLines();
    private readonly Lock opening = new Lock();
    private readonly Place place;
    private readonly Manners manners;
    private readonly DeskHelp help;
    private readonly PlaceDiary diary;
    private readonly LookTimes looks;
    private readonly PlaceVoice voice;

    private Task? work;
    private DateTimeOffset? handOverAt;

    public PlaceDesk(Place place, Manners manners, DeskHelp help)
    {
        this.place = place;
        this.manners = manners;
        this.help = help;
        diary = new PlaceDiary(place, help.Diary, help.Log);
        looks = new LookTimes(manners);
        voice = new PlaceVoice(place, manners, help, diary, looks);
    }

    public Task Closed => work ?? Task.CompletedTask;

    public bool HasReply => voice.HasReply;

    private DateTimeOffset Now => help.Time.GetUtcNow();

    private bool IsFree => voice.Open is null;

    public void Open(CancellationToken stop)
    {
        lock (opening)
        {
            work ??= Task.Run(() => WorkAsync(stop), CancellationToken.None);
        }
    }

    public void Hear(HeardMessage message, ChannelSettings settings, IRoom room)
    {
        inbox.Writer.TryWrite(() => Take(message, settings, room));
    }

    public bool TakesReply(QuestionReply reply)
    {
        return voice.IsFirstReply() && inbox.Writer.TryWrite(() => voice.Take(reply));
    }

    public void PickUp(OpenQuestion question)
    {
        inbox.Writer.TryWrite(() => voice.PickUp(question));
    }

    public void StartOver()
    {
        inbox.Writer.TryWrite(() =>
        {
            lines.Clear();
            looks.BeginAgain();
            handOverAt = null;
            voice.StartOver();
        });
    }

    private void Take(HeardMessage message, ChannelSettings settings, IRoom room)
    {
        diary.Agent = settings.Agent;
        if (message.IsForTheAgent || settings.Way == SpeakWay.Always)
        {
            lines.Add(new WaitingLine(message, message.IsForTheAgent ? Wants.AnAnswer : Wants.OneAnswerForAll, room));
            return;
        }

        lines.Add(new WaitingLine(message, Wants.Nothing, room));
        handOverAt ??= Now + manners.HandOver;
        if (settings.Way == SpeakWay.SomethingToAdd)
        {
            looks.Hears(message, Now);
        }
    }

    private async Task WorkAsync(CancellationToken stop)
    {
        while (!stop.IsCancellationRequested)
        {
            try
            {
                await WaitAsync(NextMoment(), stop);
                ReadInbox();
                await ActAsync(stop);
            }
            catch (OperationCanceledException) when (stop.IsCancellationRequested)
            {
            }
            catch (Exception problem)
            {
                await diary.WriteAsync(problem);
                await WaitAsync(Now + AfterTrouble, stop);
            }
        }
    }

    private async Task WaitAsync(DateTimeOffset? until, CancellationToken stop)
    {
        TimeSpan left = until is DateTimeOffset moment ? moment - Now : Timeout.InfiniteTimeSpan;
        if (until is not null && left <= TimeSpan.Zero)
        {
            return;
        }

        using CancellationTokenSource clock = new CancellationTokenSource(left, help.Time);
        using CancellationTokenSource either = CancellationTokenSource.CreateLinkedTokenSource(stop, clock.Token);
        try
        {
            await inbox.Reader.WaitToReadAsync(either.Token);
        }
        catch (OperationCanceledException)
        {
        }
    }

    private DateTimeOffset? NextMoment()
    {
        DateTimeOffset? look = IsFree ? looks.Next : null;
        DateTimeOffset?[] moments = [voice.NextMoment, look, look is null ? handOverAt : null];
        return moments.Min();
    }

    private void ReadInbox()
    {
        while (inbox.Reader.TryRead(out Action? take))
        {
            take();
        }
    }

    private async Task ActAsync(CancellationToken stop)
    {
        await voice.SettleAsync(stop);
        while (IsFree && (place.IsPrivate ? lines.TakeEverything() : lines.TakeTurn()) is Turn turn)
        {
            await SpeakAsync(turn, WhyItSpeaks.Asked, stop);
            ReadInbox();
        }

        await voice.TellToWaitAsync(lines.Asking, stop);
        DateTimeOffset? look = IsFree ? looks.Next : null;
        if (look <= Now && lines.TakeEverything() is Turn unasked)
        {
            await SpeakAsync(unasked, looks.IsStillInTalk ? WhyItSpeaks.StillInTalk : WhyItSpeaks.HasSomethingToAdd, stop);
        }
        else if (look is null && handOverAt <= Now)
        {
            looks.BeginAgain();
            await HandOverAsync(lines.TakePlain(), stop);
        }
    }

    private async Task SpeakAsync(Turn turn, WhyItSpeaks why, CancellationToken stop)
    {
        if (place.IsPrivate)
        {
            IEnumerable<string> texts = turn.Before.Append(turn.Asked.Message).Select((HeardMessage message) => message.Text);
            HeardMessage everything = turn.Asked.Message with { Text = string.Join('\n', texts) };
            await voice.SpeakAsync(turn.Asked with { Message = everything }, why, stop);
            return;
        }

        await HandOverAsync(turn.Before, stop);
        await voice.SpeakAsync(turn.Asked, why, stop);
    }

    private async Task HandOverAsync(IReadOnlyList<HeardMessage> heard, CancellationToken stop)
    {
        handOverAt = null;
        foreach (HeardMessage[] some in heard.Chunk(LinesAtOnce))
        {
            try
            {
                await help.Hive.HearAsync(diary.Agent, place, some, stop);
            }
            catch (Exception problem) when (problem is HiveRefusedException or HiveUnreachableException or NoHiveException)
            {
                await diary.WriteAsync(DiaryKind.WentWrong, problem.Message);
                return;
            }
        }
    }
}
