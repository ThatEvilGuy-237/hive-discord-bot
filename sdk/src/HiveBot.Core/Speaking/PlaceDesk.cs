using System.Threading.Channels;
using Hive.Client;
using HiveBot.Channels;
using HiveBot.Diaries;
using HiveBot.Hive;
using HiveBot.Listening;
using HiveBot.Questions;
using HiveBot.Speaking.Desk;

namespace HiveBot.Speaking;

public sealed class PlaceDesk
{
    private const int LinesAtOnce = 100;

    private static readonly TimeSpan AfterTrouble = TimeSpan.FromSeconds(5);

    private readonly Channel<DeskNote> inbox = Channel.CreateUnbounded<DeskNote>();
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
        inbox.Writer.TryWrite(new MessageNote(message, settings, room, Now));
    }

    public bool TakesReply(QuestionReply reply)
    {
        return voice.IsFirstReply() && inbox.Writer.TryWrite(new ReplyNote(reply));
    }

    public void PickUp(OpenQuestion question)
    {
        inbox.Writer.TryWrite(new OldQuestionNote(question));
    }

    public void StartOver()
    {
        inbox.Writer.TryWrite(new StartOverNote());
    }

    private void Take(DeskNote note)
    {
        switch (note)
        {
            case MessageNote heard:
                Take(heard);
                break;
            case ReplyNote given:
                voice.Take(given.Reply);
                break;
            case OldQuestionNote old:
                voice.PickUp(old.Question);
                break;
            case StartOverNote:
                ForgetEverything();
                break;
        }
    }

    private void ForgetEverything()
    {
        lines.Clear();
        looks.BeginAgain();
        handOverAt = null;
        voice.StartOver();
    }

    private void Take(MessageNote heard)
    {
        HeardMessage message = heard.Message;
        diary.Agent = heard.Settings.Agent;
        if (message.IsForTheAgent || heard.Settings.Way == SpeakWay.Always)
        {
            lines.Add(new WaitingLine(message, message.IsForTheAgent ? Wants.AnAnswer : Wants.OneAnswerForAll, heard.Room));
            return;
        }

        lines.Add(new WaitingLine(message, Wants.Nothing, heard.Room));
        handOverAt ??= heard.HeardAt + manners.HandOver;
        if (heard.Settings.Way == SpeakWay.SomethingToAdd)
        {
            looks.Hears(message.From.Id, heard.HeardAt);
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
        while (inbox.Reader.TryRead(out DeskNote? note))
        {
            Take(note);
        }
    }

    private async Task ActAsync(CancellationToken stop)
    {
        await voice.SettleAsync(stop);
        await AnswerWhoAskedAsync(stop);
        await voice.TellToWaitAsync(lines.Asking, stop);
        DateTimeOffset? look = IsFree ? looks.Next : null;
        if (look <= Now)
        {
            await LookWhetherToJoinAsync(stop);
        }
        else if (look is null && handOverAt <= Now)
        {
            looks.BeginAgain();
            await HandOverAsync(lines.TakePlain(), stop);
        }
    }

    private async Task AnswerWhoAskedAsync(CancellationToken stop)
    {
        Turn? turn = TakeTurn();
        while (turn is not null)
        {
            await SpeakAsync(turn, WhyItSpeaks.Asked, stop);
            ReadInbox();
            turn = TakeTurn();
        }
    }

    private Turn? TakeTurn()
    {
        if (!IsFree)
        {
            return null;
        }

        return place.IsPrivate ? lines.TakeEverything() : lines.TakeTurn();
    }

    private async Task LookWhetherToJoinAsync(CancellationToken stop)
    {
        WhyItSpeaks why = looks.IsStillInTalk ? WhyItSpeaks.StillInTalk : WhyItSpeaks.HasSomethingToAdd;
        Turn? turn = lines.TakeEverything();
        if (turn is not null)
        {
            await SpeakAsync(turn, why, stop);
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
