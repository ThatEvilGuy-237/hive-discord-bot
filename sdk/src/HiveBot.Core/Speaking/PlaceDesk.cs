using HiveBot.Channels;
using HiveBot.Listening;
using HiveBot.Questions;
using HiveBot.Speaking.Desk;

namespace HiveBot.Speaking;

public sealed class PlaceDesk
{
    private static readonly TimeSpan PauseAfterTrouble = TimeSpan.FromSeconds(5);

    private readonly WaitingLines lines = new WaitingLines();
    private readonly Lock opening = new Lock();
    private readonly Place place;
    private readonly DeskHelp help;
    private readonly DeskInbox inbox;
    private readonly PlaceDiary diary;
    private readonly LookTimes looks;
    private readonly HandOver handOver;
    private readonly PlaceMatter matter;
    private readonly PlaceVoice voice;

    private Task? work;

    public PlaceDesk(Place place, Manners manners, DeskHelp help)
    {
        this.place = place;
        this.help = help;
        inbox = new DeskInbox(help.Time);
        diary = new PlaceDiary(place, help.Diary, help.Log);
        looks = new LookTimes(manners);
        handOver = new HandOver(place, manners, help, diary);
        RoomVoice room = new RoomVoice(place, diary, help.Log);
        matter = new PlaceMatter(place, manners, help, diary, room);
        voice = new PlaceVoice(new PlaceNotes(place, manners), help, diary, looks, matter, room);
    }

    public Task Closed => work ?? Task.CompletedTask;

    public bool HasReply => matter.HasReply;

    private DateTimeOffset Now => help.Time.GetUtcNow();

    public void Open(CancellationToken stop)
    {
        lock (opening)
        {
            work ??= Task.Run(() => WorkAsync(stop), CancellationToken.None);
        }
    }

    public void Hear(HeardMessage message, ChannelSettings settings, IRoom room)
    {
        inbox.Put(new MessageNote(message, settings, room, Now));
    }

    public bool TakesReply(QuestionReply reply)
    {
        return matter.IsFirstReply() && inbox.Put(new ReplyNote(reply));
    }

    public void PickUp(OpenQuestion question)
    {
        inbox.Put(new OldQuestionNote(question));
    }

    public void StartOver()
    {
        inbox.Put(new StartOverNote());
    }

    private static Wants FindWhatItWants(MessageNote heard)
    {
        if (heard.Message.IsForTheAgent)
        {
            return Wants.AnAnswer;
        }

        return heard.Settings.Way == SpeakWay.Always ? Wants.OneAnswerForAll : Wants.Nothing;
    }

    private async Task WorkAsync(CancellationToken stop)
    {
        while (!stop.IsCancellationRequested)
        {
            try
            {
                await inbox.WaitAsync(FindNextMoment(), stop);
                ReadInbox();
                await ActAsync(stop);
            }
            catch (OperationCanceledException) when (stop.IsCancellationRequested)
            {
            }
            catch (Exception problem)
            {
                await diary.WriteAsync(problem);
                await inbox.WaitAsync(Now + PauseAfterTrouble, stop);
            }
        }
    }

    private DateTimeOffset? FindNextMoment()
    {
        if (!matter.IsOpen)
        {
            return looks.Next ?? handOver.At;
        }

        DateTimeOffset?[] moments = [matter.NextMoment, handOver.At];
        return moments.Min();
    }

    private void ReadInbox()
    {
        DeskNote? note = inbox.TakeNext();
        while (note is not null)
        {
            Take(note);
            note = inbox.TakeNext();
        }
    }

    private void Take(DeskNote note)
    {
        switch (note)
        {
            case MessageNote heard:
                Take(heard);
                break;
            case ReplyNote given:
                matter.Take(given.Reply);
                break;
            case OldQuestionNote old:
                matter.PickUp(old.Question);
                break;
            case StartOverNote:
                ForgetEverything();
                break;
        }
    }

    private void Take(MessageNote heard)
    {
        HeardMessage message = heard.Message;
        diary.Agent = heard.Settings.Agent;
        Wants wants = FindWhatItWants(heard);
        lines.Add(new WaitingLine(message, wants, heard.Room));
        if (wants != Wants.Nothing)
        {
            return;
        }

        handOver.Plan(heard.HeardAt);
        if (heard.Settings.Way == SpeakWay.SomethingToAdd)
        {
            looks.Hears(message.From.Id, heard.HeardAt);
        }
    }

    private void ForgetEverything()
    {
        lines.Clear();
        looks.BeginAgain();
        handOver.Cancel();
        matter.Drop();
    }

    private async Task ActAsync(CancellationToken stop)
    {
        HeardReply? goesOn = await matter.SettleAsync(stop);
        if (goesOn is not null)
        {
            await voice.TakeAsync(goesOn, stop);
        }

        await AnswerWhoAskedAsync(stop);
        await matter.TellToWaitAsync(lines.Asking, stop);
        DateTimeOffset? look = matter.IsOpen ? null : looks.Next;
        if (look <= Now)
        {
            await LookWhetherToJoinAsync(stop);
        }
        else if (look is null && handOver.At <= Now)
        {
            looks.BeginAgain();
            await handOver.SendAsync(lines.TakePlain(), stop);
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
        if (matter.IsOpen)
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
            await voice.SpeakAsync(turn.InOneMessage(), why, stop);
            return;
        }

        await handOver.SendAsync(turn.Before, stop);
        await voice.SpeakAsync(turn.Asked, why, stop);
    }
}
