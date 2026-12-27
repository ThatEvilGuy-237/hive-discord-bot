using HiveBot.Diaries;
using HiveBot.Hive;
using HiveBot.Listening;
using HiveBot.Questions;

namespace HiveBot.Speaking;

public sealed class PlaceMatter(Place place, BotTiming timing, DeskHelp help, PlaceDiary diary, RoomVoice voice)
{
    private OpenMatter? open;
    private int replies;

    public bool IsOpen => open is not null;

    public bool HasReply => replies > 0;

    public DateTimeOffset? NextMoment
    {
        get
        {
            if (open is null)
            {
                return null;
            }

            if (open.Reply is not null || open.IsDropped)
            {
                return Now;
            }

            DateTimeOffset end = EndOf(open.Question);
            return end < open.LooksElsewhereAt ? end : open.LooksElsewhereAt;
        }
    }

    private DateTimeOffset Now => help.Time.GetUtcNow();

    public bool IsFirstReply()
    {
        return Interlocked.Exchange(ref replies, 1) == 0;
    }

    public void Take(QuestionReply reply)
    {
        if (open?.Question.Id == reply.Question)
        {
            open.Reply = reply;
        }
    }

    public void PickUp(OpenQuestion question)
    {
        diary.Agent = question.Agent;
        open ??= new OpenMatter(question, null, false);
    }

    public void Drop()
    {
        if (open is not null)
        {
            open.IsDropped = true;
        }
    }

    public async Task AskAsync(OpenQuestion question, WaitingLine asked, bool byItself, CancellationToken stop)
    {
        Interlocked.Exchange(ref replies, 0);
        await help.Questions.SaveAsync(question, stop);
        string message = await asked.Room.AskAsync(question, stop);
        OpenQuestion shown = question with { MessageId = message };
        open = new OpenMatter(shown, asked, byItself);
        open.LooksElsewhereAt = Now + timing.CheckElsewhereEvery;
        await help.Questions.SaveAsync(shown, stop);
        await diary.WriteAsync(DiaryKind.AskedFirst, shown.Text, shown.Asker, shown.Wait.Run);
    }

    public async Task<HeardReply?> SettleAsync(CancellationToken stop)
    {
        if (open is null)
        {
            return null;
        }

        OpenMatter matter = open;
        if (matter.IsDropped)
        {
            await ForgetAsync(matter, stop);
            return null;
        }

        if (matter.Reply is not null)
        {
            string answered = SayWhatWasAnswered(matter.Question, matter.Reply);
            return await GoOnAsync(matter, answered, stop);
        }

        if (EndOf(matter.Question) <= Now)
        {
            await EndWithoutAnswerAsync(matter, stop);
            return null;
        }

        return matter.LooksElsewhereAt <= Now ? await LookElsewhereAsync(matter, stop) : null;
    }

    public async Task TellToWaitAsync(IEnumerable<WaitingLine> asking, CancellationToken stop)
    {
        if (open is null)
        {
            return;
        }

        IReadOnlyList<WaitingLine> notToldYet = [.. asking.Where(open.TellsFirstTime)];
        foreach (WaitingLine line in notToldYet)
        {
            await voice.TrySayingAsync(help.Words.OneMoment, line, stop);
        }
    }

    private DateTimeOffset EndOf(OpenQuestion question)
    {
        return question.AskedAt + timing.WaitForAnAnswer;
    }

    private async Task ForgetAsync(OpenMatter matter, CancellationToken stop)
    {
        open = null;
        await help.Questions.RemoveAsync(matter.Question, stop);
        await help.Hive.WithdrawAsync(matter.Question, stop);
    }

    private async Task EndWithoutAnswerAsync(OpenMatter matter, CancellationToken stop)
    {
        await CloseAsync(matter, help.Words.NobodyAnswered, stop);
        await help.Hive.WithdrawAsync(matter.Question, stop);
    }

    private async Task<HeardReply?> LookElsewhereAsync(OpenMatter matter, CancellationToken stop)
    {
        matter.LooksElsewhereAt = Now + timing.CheckElsewhereEvery;
        bool stillWaits = await help.Hive.StillWaitsAsync(matter.Question, stop);
        return stillWaits ? null : await GoOnAsync(matter, help.Words.AnsweredElsewhere, stop);
    }

    private async Task<HeardReply> GoOnAsync(OpenMatter matter, string outcome, CancellationToken stop)
    {
        IRoom room = await CloseAsync(matter, outcome, stop);
        WaitingLine asked = matter.Asked ?? RememberAsked(matter.Question, room);
        using (room.ShowTyping())
        {
            AgentReply reply = await HearHowItGoesOnAsync(matter, stop);
            return new HeardReply(reply, asked, matter.ByItself);
        }
    }

    private Task<AgentReply> HearHowItGoesOnAsync(OpenMatter matter, CancellationToken stop)
    {
        if (matter.Reply is null)
        {
            return help.Hive.FollowAsync(matter.Question, stop);
        }

        return help.Hive.AnswerAsync(matter.Question, matter.Reply, stop);
    }

    private WaitingLine RememberAsked(OpenQuestion question, IRoom room)
    {
        HeardMessage message = new HeardMessage(string.Empty, place, question.Asker, question.Text, true, question.AskedAt);
        return new WaitingLine(message, Wants.AnAnswer, room);
    }

    private async Task<IRoom> CloseAsync(OpenMatter matter, string outcome, CancellationToken stop)
    {
        open = null;
        await help.Questions.RemoveAsync(matter.Question, stop);
        IRoom room = matter.Asked?.Room ?? await FindRoomAsync(stop);
        await room.CloseAsync(matter.Question, outcome, stop);
        await diary.WriteAsync(DiaryKind.GotAReply, outcome, matter.Question.Asker, matter.Question.Wait.Run);
        return room;
    }

    private async Task<IRoom> FindRoomAsync(CancellationToken stop)
    {
        IRoom? room = await help.Places.Value.RoomOfAsync(place, stop);
        return room ?? throw new InvalidOperationException($"{place.Name} is no longer there.");
    }

    private string SayWhatWasAnswered(OpenQuestion question, QuestionReply reply)
    {
        if (!question.IsYesOrNo)
        {
            return help.Words.SaidWords.Fill("name", reply.By.Name).Fill("words", reply.Words ?? string.Empty);
        }

        string sentence = reply.IsYes ? help.Words.SaidYes : help.Words.SaidNo;
        return sentence.Fill("name", reply.By.Name);
    }
}
