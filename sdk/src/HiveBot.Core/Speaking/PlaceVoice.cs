using HiveBot.Diaries;
using HiveBot.Hive;
using HiveBot.Listening;
using HiveBot.Questions;
using Microsoft.Extensions.Logging;

namespace HiveBot.Speaking;

public sealed class PlaceVoice(Place place, Manners manners, DeskHelp help, PlaceDiary diary, LookTimes looks)
{
    private readonly PlaceNotes notes = new PlaceNotes(place, manners);
    private int replies;

    public OpenMatter? Open { get; private set; }

    public bool HasReply => replies > 0;

    public DateTimeOffset? NextMoment
    {
        get
        {
            if (Open is null)
            {
                return null;
            }

            if (Open.Reply is not null || Open.IsDropped)
            {
                return Now;
            }

            DateTimeOffset end = EndOf(Open.Question);
            return end < Open.LooksElsewhereAt ? end : Open.LooksElsewhereAt;
        }
    }

    private DateTimeOffset Now => help.Time.GetUtcNow();

    public bool IsFirstReply()
    {
        return Interlocked.Exchange(ref replies, 1) == 0;
    }

    public void Take(QuestionReply reply)
    {
        if (Open?.Question.Id == reply.Question)
        {
            Open.Reply = reply;
        }
    }

    public void PickUp(OpenQuestion question)
    {
        diary.Agent = question.Agent;
        Open ??= new OpenMatter(question, null, false);
    }

    public void StartOver()
    {
        if (Open is not null)
        {
            Open.IsDropped = true;
        }
    }

    public async Task SpeakAsync(WaitingLine asked, WhyItSpeaks why, CancellationToken stop)
    {
        bool byItself = why != WhyItSpeaks.Asked;
        AgentAsk ask = new AgentAsk(diary.Agent, asked.Message, notes.Write(why, Now));
        try
        {
            AgentReply reply;
            using (byItself ? NoTyping.Instance : asked.Room.ShowTyping())
            {
                reply = await help.Hive.AskAsync(ask, stop);
            }

            await TakeAsync(reply, asked, byItself, stop);
        }
        catch (Exception problem) when (!stop.IsCancellationRequested)
        {
            looks.SaysNothing(Now);
            await diary.WriteAsync(problem);
            await TrySayingAsync(help.Words.CannotThink, asked, stop);
        }
    }

    public async Task SettleAsync(CancellationToken stop)
    {
        if (Open is null)
        {
            return;
        }

        OpenMatter matter = Open;
        if (matter.IsDropped)
        {
            await DropAsync(matter, stop);
        }
        else if (matter.Reply is not null)
        {
            await GoOnAsync(matter, SayWhatWasAnswered(matter.Question, matter.Reply), stop);
        }
        else if (EndOf(matter.Question) <= Now)
        {
            await EndWithoutAnswerAsync(matter, stop);
        }
        else if (matter.LooksElsewhereAt <= Now)
        {
            await LookElsewhereAsync(matter, stop);
        }
    }

    public async Task TellToWaitAsync(IEnumerable<WaitingLine> asking, CancellationToken stop)
    {
        if (Open is null)
        {
            return;
        }

        IReadOnlyList<WaitingLine> notToldYet = [.. asking.Where(Open.TellsFirstTime)];
        foreach (WaitingLine line in notToldYet)
        {
            await TrySayingAsync(help.Words.OneMoment, line, stop);
        }
    }

    private DateTimeOffset EndOf(OpenQuestion question)
    {
        return question.AskedAt + manners.WaitForAnAnswer;
    }

    private async Task TakeAsync(AgentReply reply, WaitingLine asked, bool byItself, CancellationToken stop)
    {
        switch (reply.Kind)
        {
            case ReplyKind.Asks:
                await AskFirstAsync(reply.Question!, asked, byItself, stop);
                break;
            case ReplyKind.Fails:
                await SayItCannotThinkAsync(reply, asked, stop);
                break;
            default:
                await SayOrKeepQuietAsync(reply, asked, byItself, stop);
                break;
        }
    }

    private async Task SayItCannotThinkAsync(AgentReply reply, WaitingLine asked, CancellationToken stop)
    {
        looks.SaysNothing(Now);
        await diary.WriteAsync(DiaryKind.WentWrong, reply.Text, asked.Message.From, reply.Run);
        await TrySayingAsync(help.Words.CannotThink, asked, stop);
    }

    private async Task SayOrKeepQuietAsync(AgentReply reply, WaitingLine asked, bool byItself, CancellationToken stop)
    {
        bool isSilent = Silence.Is(reply.Text);
        bool mayKeepQuiet = byItself || asked.Wants != Wants.AnAnswer;
        if (isSilent && mayKeepQuiet)
        {
            looks.SaysNothing(Now);
            await diary.WriteAsync(DiaryKind.SaidNothing, string.Empty, null, reply.Run);
            return;
        }

        await SayAsync(isSilent ? help.Words.NoAnswer : reply.Text, asked, stop);
        looks.Speaks(asked.Message.From.Id, byItself, Now);
        await diary.WriteAsync(byItself ? DiaryKind.JoinedIn : DiaryKind.Answered, reply.Text, asked.Message.From, reply.Run);
    }

    private async Task AskFirstAsync(OpenQuestion question, WaitingLine asked, bool byItself, CancellationToken stop)
    {
        Interlocked.Exchange(ref replies, 0);
        await help.Questions.SaveAsync(question, stop);
        string message = await asked.Room.AskAsync(question, stop);
        OpenQuestion shown = question with { MessageId = message };
        Open = new OpenMatter(shown, asked, byItself);
        Open.LooksElsewhereAt = Now + manners.LookElsewhere;
        looks.BeginAgain();
        await help.Questions.SaveAsync(shown, stop);
        await diary.WriteAsync(DiaryKind.AskedFirst, shown.Text, shown.Asker, shown.Wait.Run);
    }

    private async Task DropAsync(OpenMatter matter, CancellationToken stop)
    {
        Open = null;
        await help.Questions.RemoveAsync(matter.Question, stop);
        await help.Hive.WithdrawAsync(matter.Question, stop);
    }

    private async Task EndWithoutAnswerAsync(OpenMatter matter, CancellationToken stop)
    {
        await CloseAsync(matter, help.Words.NobodyAnswered, stop);
        await help.Hive.WithdrawAsync(matter.Question, stop);
    }

    private async Task LookElsewhereAsync(OpenMatter matter, CancellationToken stop)
    {
        matter.LooksElsewhereAt = Now + manners.LookElsewhere;
        bool stillWaits = await help.Hive.StillWaitsAsync(matter.Question, stop);
        if (!stillWaits)
        {
            await GoOnAsync(matter, help.Words.AnsweredElsewhere, stop);
        }
    }

    private async Task GoOnAsync(OpenMatter matter, string outcome, CancellationToken stop)
    {
        IRoom room = await CloseAsync(matter, outcome, stop);
        AgentReply reply;
        using (room.ShowTyping())
        {
            reply = await HearHowItGoesOnAsync(matter, stop);
        }

        WaitingLine asked = matter.Asked ?? RememberAsked(matter.Question, room);
        await TakeAsync(reply, asked, matter.ByItself, stop);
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
        Open = null;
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

    private Task SayAsync(string text, WaitingLine asked, CancellationToken stop)
    {
        bool isAnAnswer = asked.Wants == Wants.AnAnswer && asked.Message.Id.Length > 0;
        Speech speech = new Speech(text, diary.Agent, isAnAnswer ? asked.Message.Id : null);
        return asked.Room.SayAsync(speech, stop);
    }

    private async Task TrySayingAsync(string text, WaitingLine asked, CancellationToken stop)
    {
        if (asked.Wants != Wants.AnAnswer)
        {
            return;
        }

        try
        {
            await SayAsync(text, asked, stop);
        }
        catch (Exception problem) when (!stop.IsCancellationRequested)
        {
            help.Log.LogDebug(problem, "Nothing can be said in {Place}.", place.Name);
        }
    }
}
