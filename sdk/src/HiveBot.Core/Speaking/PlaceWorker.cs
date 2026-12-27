using HiveBot.Channels;
using HiveBot.Listening;
using HiveBot.Questions;
using HiveBot.Speaking.Inbox;

namespace HiveBot.Speaking;

public sealed class PlaceWorker
{
    private static readonly TimeSpan PauseAfterTrouble = TimeSpan.FromSeconds(5);

    private readonly WaitingMessages messages = new WaitingMessages();
    private readonly Lock opening = new Lock();
    private readonly Place place;
    private readonly WorkerServices services;
    private readonly WorkerInbox inbox;
    private readonly PlaceDiary diary;
    private readonly JoinInTimer joinIn;
    private readonly OverheardSender overheard;
    private readonly PendingQuestionHandler pending;
    private readonly AgentRunner agent;

    private Task? work;

    public PlaceWorker(Place place, BotTiming timing, WorkerServices services)
    {
        this.place = place;
        this.services = services;
        inbox = new WorkerInbox(services.Time);
        diary = new PlaceDiary(place, services.Diary, services.Log);
        joinIn = new JoinInTimer(timing);
        overheard = new OverheardSender(place, timing, services, diary);
        RoomSpeaker speaker = new RoomSpeaker(place, services.Log);
        pending = new PendingQuestionHandler(place, timing, services, diary, speaker);
        agent = new AgentRunner(new AgentNotes(place, timing), services, diary, joinIn, pending, speaker);
    }

    public Task Closed => work ?? Task.CompletedTask;

    public bool HasReply => pending.HasReply;

    private DateTimeOffset Now => services.Time.GetUtcNow();

    public void Open(CancellationToken stop)
    {
        lock (opening)
        {
            work ??= Task.Run(() => WorkAsync(stop), CancellationToken.None);
        }
    }

    public void Hear(HeardMessage message, ChannelSettings settings, IRoom room)
    {
        inbox.Put(new MessageItem(message, settings, room, Now));
    }

    public bool TryTakeReply(QuestionReply reply)
    {
        return pending.TryClaimReply() && inbox.Put(new ReplyItem(reply));
    }

    public void ResumeQuestion(OpenQuestion question)
    {
        inbox.Put(new OpenQuestionItem(question));
    }

    public void StartOver()
    {
        inbox.Put(new StartOverItem());
    }

    private static Wants FindWhatItWants(MessageItem heard)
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
        if (!pending.IsOpen)
        {
            return joinIn.NextCheck ?? overheard.At;
        }

        DateTimeOffset?[] moments = [pending.NextMoment, overheard.At];
        return moments.Min();
    }

    private void ReadInbox()
    {
        InboxItem? item = inbox.TakeNext();
        while (item is not null)
        {
            Take(item);
            item = inbox.TakeNext();
        }
    }

    private void Take(InboxItem item)
    {
        switch (item)
        {
            case MessageItem heard:
                Take(heard);
                break;
            case ReplyItem given:
                pending.Take(given.Reply);
                break;
            case OpenQuestionItem open:
                pending.Resume(open.Question);
                break;
            case StartOverItem:
                ForgetEverything();
                break;
        }
    }

    private void Take(MessageItem heard)
    {
        HeardMessage message = heard.Message;
        diary.Agent = heard.Settings.Agent;
        Wants wants = FindWhatItWants(heard);
        messages.Add(new WaitingMessage(message, heard.Settings.Agent, wants, heard.Room));
        if (wants != Wants.Nothing)
        {
            return;
        }

        overheard.Schedule(heard.HeardAt);
        if (heard.Settings.Way == SpeakWay.SomethingToAdd)
        {
            joinIn.AddMessage(message.From.Id, heard.HeardAt);
        }
    }

    private void ForgetEverything()
    {
        messages.Clear();
        joinIn.Reset();
        overheard.Cancel();
        pending.Drop();
    }

    private async Task ActAsync(CancellationToken stop)
    {
        ReplyToSay? answer = await pending.ContinueAsync(stop);
        if (answer is not null)
        {
            await agent.HandleAsync(answer, stop);
        }

        await AnswerWhoAskedAsync(stop);
        await pending.TellToWaitAsync(messages.Asking, stop);
        DateTimeOffset? nextCheck = pending.IsOpen ? null : joinIn.NextCheck;
        if (nextCheck <= Now)
        {
            await CheckWhetherToJoinAsync(stop);
        }
        else if (nextCheck is null && overheard.At <= Now)
        {
            joinIn.Reset();
            await overheard.SendAsync(messages.TakeOverheard(), stop);
        }
    }

    private async Task AnswerWhoAskedAsync(CancellationToken stop)
    {
        Turn? turn = TakeNextTurn();
        while (turn is not null)
        {
            await SpeakAsync(turn, WhyItSpeaks.Asked, stop);
            ReadInbox();
            turn = TakeNextTurn();
        }
    }

    private Turn? TakeNextTurn()
    {
        if (pending.IsOpen)
        {
            return null;
        }

        return place.IsPrivate ? messages.TakeEverything() : messages.TakeNextTurn();
    }

    private async Task CheckWhetherToJoinAsync(CancellationToken stop)
    {
        WhyItSpeaks why = joinIn.IsStillInTalk ? WhyItSpeaks.StillInTalk : WhyItSpeaks.HasSomethingToAdd;
        Turn? turn = messages.TakeEverything();
        if (turn is not null)
        {
            await SpeakAsync(turn, why, stop);
        }
    }

    private async Task SpeakAsync(Turn turn, WhyItSpeaks why, CancellationToken stop)
    {
        if (place.IsPrivate)
        {
            await agent.RunAsync(turn.InOneMessage(), why, stop);
            return;
        }

        await overheard.SendAsync(turn.Before, stop);
        await agent.RunAsync(turn.Asked, why, stop);
    }
}
