using Hive.Client;
using HiveBot.Diaries;
using HiveBot.Hive;
using HiveBot.Listening;
using HiveBot.Questions;
using Microsoft.Extensions.Logging;

namespace HiveBot.Speaking;

public sealed class PlaceVoice(Place place, Manners manners, DeskHelp help, PlaceDiary diary, LookTimes looks)
{
    private const string StillWorks = "busy";

    private static readonly TimeSpan[] Patience = [TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(10)];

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

            DateTimeOffset end = Open.Question.AskedAt + manners.WaitForAnAnswer;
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
        try
        {
            AgentReply reply;
            using (why == WhyItSpeaks.Asked ? asked.Room.ShowTyping() : NoTyping.Instance)
            {
                AgentAsk ask = new AgentAsk(diary.Agent, asked.Message, notes.For(why, Now));
                reply = await TryAsync(() => help.Hive.AskAsync(ask, stop), stop);
            }

            await TakeAsync(reply, asked, why != WhyItSpeaks.Asked, stop);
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
        if (Open is not OpenMatter matter)
        {
            return;
        }

        OpenQuestion question = matter.Question;
        if (matter.IsDropped)
        {
            Open = null;
            await help.Questions.RemoveAsync(question, stop);
            await help.Hive.WithdrawAsync(question, stop);
        }
        else if (matter.Reply is QuestionReply reply)
        {
            await GoOnAsync(matter, OutcomeOf(question, reply), () => help.Hive.AnswerAsync(question, reply, stop), stop);
        }
        else if (question.AskedAt + manners.WaitForAnAnswer <= Now)
        {
            await CloseAsync(matter, help.Words.NobodyAnswered, stop);
            await help.Hive.WithdrawAsync(question, stop);
        }
        else if (matter.LooksElsewhereAt <= Now)
        {
            matter.LooksElsewhereAt = Now + manners.LookElsewhere;
            if (!await help.Hive.StillWaitsAsync(question, stop))
            {
                await GoOnAsync(matter, help.Words.AnsweredElsewhere, () => help.Hive.FollowAsync(question, stop), stop);
            }
        }
    }

    public async Task TellToWaitAsync(IEnumerable<WaitingLine> asking, CancellationToken stop)
    {
        if (Open is null)
        {
            return;
        }

        foreach (WaitingLine line in asking.Where(Open.TellsFirstTime).ToList())
        {
            await TrySayingAsync(help.Words.OneMoment, line, stop);
        }
    }

    private async Task TakeAsync(AgentReply reply, WaitingLine asked, bool byItself, CancellationToken stop)
    {
        bool isSilent = Silence.Is(reply.Text);
        if (reply.Kind == ReplyKind.Asks)
        {
            await AskFirstAsync(reply.Question!, asked, byItself, stop);
        }
        else if (reply.Kind == ReplyKind.Fails)
        {
            looks.SaysNothing(Now);
            await diary.WriteAsync(DiaryKind.WentWrong, reply.Text, asked.Message.From, reply.Run);
            await TrySayingAsync(help.Words.CannotThink, asked, stop);
        }
        else if (isSilent && (byItself || asked.Wants != Wants.AnAnswer))
        {
            looks.SaysNothing(Now);
            await diary.WriteAsync(DiaryKind.SaidNothing, string.Empty, null, reply.Run);
        }
        else
        {
            await SayAsync(isSilent ? help.Words.NoAnswer : reply.Text, asked, stop);
            looks.Speaks(asked.Message.From.Id, byItself, Now);
            await diary.WriteAsync(byItself ? DiaryKind.JoinedIn : DiaryKind.Answered, reply.Text, asked.Message.From, reply.Run);
        }
    }

    private async Task AskFirstAsync(OpenQuestion question, WaitingLine asked, bool byItself, CancellationToken stop)
    {
        Interlocked.Exchange(ref replies, 0);
        await help.Questions.AddAsync(question, stop);
        OpenQuestion shown = question with { MessageId = await asked.Room.AskAsync(question, stop) };
        Open = new OpenMatter(shown, asked, byItself);
        Open.LooksElsewhereAt = Now + manners.LookElsewhere;
        looks.BeginAgain();
        await help.Questions.ChangeAsync(shown, stop);
        await diary.WriteAsync(DiaryKind.AskedFirst, shown.Text, shown.Asker, shown.Run);
    }

    private async Task GoOnAsync(OpenMatter matter, string outcome, Func<Task<AgentReply>> goOn, CancellationToken stop)
    {
        OpenQuestion question = matter.Question;
        IRoom room = await CloseAsync(matter, outcome, stop);
        AgentReply reply;
        using (room.ShowTyping())
        {
            reply = await TryAsync(goOn, stop);
        }

        HeardMessage before = new HeardMessage(string.Empty, place, question.Asker, question.Text, true, question.AskedAt);
        await TakeAsync(reply, matter.Asked ?? new WaitingLine(before, Wants.AnAnswer, room), matter.ByItself, stop);
    }

    private async Task<IRoom> CloseAsync(OpenMatter matter, string outcome, CancellationToken stop)
    {
        Open = null;
        await help.Questions.RemoveAsync(matter.Question, stop);
        IRoom room = matter.Asked?.Room
            ?? await help.Places.Value.RoomOfAsync(place, stop)
            ?? throw new InvalidOperationException($"{place.Name} is no longer there.");
        await room.CloseAsync(matter.Question, outcome, stop);
        await diary.WriteAsync(DiaryKind.GotAReply, outcome, matter.Question.Asker, matter.Question.Run);
        return room;
    }

    private string OutcomeOf(OpenQuestion question, QuestionReply reply)
    {
        string sentence = !question.IsYesOrNo ? help.Words.SaidWords : reply.IsYes ? help.Words.SaidYes : help.Words.SaidNo;
        return BotWords.Fill(sentence, reply.By.Name, reply.Words ?? string.Empty);
    }

    private Task SayAsync(string text, WaitingLine asked, CancellationToken stop)
    {
        bool isAnAnswer = asked.Wants == Wants.AnAnswer && asked.Message.Id.Length > 0;
        return asked.Room.SayAsync(new Speech(text, diary.Agent, isAnAnswer ? asked.Message.Id : null), stop);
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

    private async Task<AgentReply> TryAsync(Func<Task<AgentReply>> ask, CancellationToken stop)
    {
        for (int tries = 0; ; tries += 1)
        {
            try
            {
                return await ask();
            }
            catch (HiveRefusedException refused) when (refused.Reason == StillWorks && tries < Patience.Length)
            {
                await Task.Delay(Patience[tries], help.Time, stop);
            }
            catch (Exception problem) when (problem is HiveRefusedException or HiveUnreachableException or NoHiveException)
            {
                return AgentReply.Fails(problem.Message);
            }
        }
    }
}
