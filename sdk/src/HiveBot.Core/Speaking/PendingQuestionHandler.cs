using HiveBot.Diaries;
using HiveBot.Hive;
using HiveBot.Ids;
using HiveBot.Listening;
using HiveBot.Questions;
using HiveBot.Texts;

namespace HiveBot.Speaking;

public sealed class PendingQuestionHandler(Place place, BotTiming timing, WorkerServices services, PlaceDiary diary, RoomSpeaker speaker)
{
    private PendingQuestion? current;
    private bool hasReply;

    public bool IsOpen => current is not null;

    public bool HasReply => Volatile.Read(ref hasReply);

    public DateTimeOffset? NextMoment
    {
        get
        {
            if (current is null)
            {
                return null;
            }

            if (current.Reply is not null || current.IsDropped)
            {
                return Now;
            }

            DateTimeOffset end = EndOf(current.Question);
            return end < current.ChecksElsewhereAt ? end : current.ChecksElsewhereAt;
        }
    }

    private DateTimeOffset Now => services.Time.GetUtcNow();

    public bool TryClaimReply()
    {
        return !Interlocked.Exchange(ref hasReply, true);
    }

    public void Take(QuestionReply reply)
    {
        if (current?.Question.Id == reply.Question)
        {
            current.Reply = reply;
        }
    }

    public void Resume(OpenQuestion question)
    {
        diary.Agent = question.Agent;
        current ??= new PendingQuestion(question, null, false);
    }

    public void Drop()
    {
        if (current is not null)
        {
            current.IsDropped = true;
        }
    }

    public async Task AskAsync(OpenQuestion question, WaitingMessage asked, bool byItself, CancellationToken stop)
    {
        Volatile.Write(ref hasReply, false);
        await services.Questions.SaveAsync(question, stop);
        MessageId message = await asked.Room.AskAsync(question, stop);
        OpenQuestion shown = question with { MessageId = message };
        current = new PendingQuestion(shown, asked, byItself);
        current.ChecksElsewhereAt = Now + timing.CheckElsewhereEvery;
        await services.Questions.SaveAsync(shown, stop);
        await diary.WriteAsync(DiaryKind.AskedFirst, shown.Text, shown.Asker, shown.Wait.Run);
    }

    public async Task<ReplyToSay?> ContinueAsync(CancellationToken stop)
    {
        if (current is null)
        {
            return null;
        }

        PendingQuestion pending = current;
        if (pending.IsDropped)
        {
            await ForgetAsync(pending, stop);
            return null;
        }

        if (pending.Reply is not null)
        {
            string answered = SayWhatWasAnswered(pending.Question, pending.Reply);
            return await ContinueRunAsync(pending, answered, stop);
        }

        if (EndOf(pending.Question) <= Now)
        {
            await EndWithoutAnswerAsync(pending, stop);
            return null;
        }

        return pending.ChecksElsewhereAt <= Now ? await CheckElsewhereAsync(pending, stop) : null;
    }

    public async Task TellToWaitAsync(IEnumerable<WaitingMessage> asking, CancellationToken stop)
    {
        if (current is null)
        {
            return;
        }

        IReadOnlyList<WaitingMessage> notToldYet = [.. asking.Where(current.IsFirstTimeToTell)];
        foreach (WaitingMessage message in notToldYet)
        {
            await speaker.TrySayingAsync(services.Words.OneMoment, message, stop);
        }
    }

    private DateTimeOffset EndOf(OpenQuestion question)
    {
        return question.AskedAt + timing.WaitForAnAnswer;
    }

    private async Task ForgetAsync(PendingQuestion pending, CancellationToken stop)
    {
        current = null;
        await services.Questions.RemoveAsync(pending.Question, stop);
        await services.Hive.WithdrawAsync(pending.Question, stop);
    }

    private async Task EndWithoutAnswerAsync(PendingQuestion pending, CancellationToken stop)
    {
        await CloseAsync(pending, services.Words.NobodyAnswered, stop);
        await services.Hive.WithdrawAsync(pending.Question, stop);
    }

    private async Task<ReplyToSay?> CheckElsewhereAsync(PendingQuestion pending, CancellationToken stop)
    {
        pending.ChecksElsewhereAt = Now + timing.CheckElsewhereEvery;
        bool stillWaits = await services.Hive.StillWaitsAsync(pending.Question, stop);
        return stillWaits ? null : await ContinueRunAsync(pending, services.Words.AnsweredElsewhere, stop);
    }

    private async Task<ReplyToSay> ContinueRunAsync(PendingQuestion pending, string outcome, CancellationToken stop)
    {
        IRoom room = await CloseAsync(pending, outcome, stop);
        WaitingMessage asked = pending.Asked ?? RememberAsked(pending.Question, room);
        using (room.ShowTyping())
        {
            AgentReply reply = await ReadNextReplyAsync(pending, stop);
            return new ReplyToSay(reply, asked, pending.ByItself);
        }
    }

    private Task<AgentReply> ReadNextReplyAsync(PendingQuestion pending, CancellationToken stop)
    {
        if (pending.Reply is null)
        {
            return services.Hive.FollowAsync(pending.Question, stop);
        }

        return services.Hive.AnswerAsync(pending.Question, pending.Reply, stop);
    }

    private WaitingMessage RememberAsked(OpenQuestion question, IRoom room)
    {
        HeardMessage message = new HeardMessage(place, question.Asker, question.Text, true, question.AskedAt);
        return new WaitingMessage(message, question.Agent, Wants.AnAnswer, room);
    }

    private async Task<IRoom> CloseAsync(PendingQuestion pending, string outcome, CancellationToken stop)
    {
        current = null;
        await services.Questions.RemoveAsync(pending.Question, stop);
        IRoom room = pending.Asked?.Room ?? await FindRoomAsync(stop);
        await room.CloseAsync(pending.Question, outcome, stop);
        await diary.WriteAsync(DiaryKind.GotAReply, outcome, pending.Question.Asker, pending.Question.Wait.Run);
        return room;
    }

    private async Task<IRoom> FindRoomAsync(CancellationToken stop)
    {
        IRoom? room = await services.Places.Value.RoomOfAsync(place, stop);
        return room ?? throw new InvalidOperationException($"{place.Name} is no longer there.");
    }

    private string SayWhatWasAnswered(OpenQuestion question, QuestionReply reply)
    {
        if (!question.IsYesOrNo)
        {
            return services.Words.SaidWords.Fill(Mark.Name, reply.By.Name).Fill(Mark.Words, reply.Words ?? string.Empty);
        }

        string sentence = reply.IsYes ? services.Words.SaidYes : services.Words.SaidNo;
        return sentence.Fill(Mark.Name, reply.By.Name);
    }
}
