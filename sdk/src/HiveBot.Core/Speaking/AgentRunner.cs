using HiveBot.Diaries;
using HiveBot.Hive;

namespace HiveBot.Speaking;

public sealed class AgentRunner(
    AgentNotes notes,
    WorkerServices services,
    PlaceDiary diary,
    JoinInTimer joinIn,
    PendingQuestionHandler pending,
    RoomSpeaker speaker)
{
    private DateTimeOffset Now => services.Time.GetUtcNow();

    public async Task RunAsync(WaitingMessage asked, WhyItSpeaks why, CancellationToken stop)
    {
        bool byItself = why != WhyItSpeaks.Asked;
        AgentAsk ask = new AgentAsk(asked.Agent, asked.Message, notes.Write(why, Now));
        try
        {
            AgentReply reply;
            using (byItself ? NoTyping.Instance : asked.Room.ShowTyping())
            {
                reply = await services.Hive.AskAsync(ask, stop);
            }

            await HandleAsync(new ReplyToSay(reply, asked, byItself), stop);
        }
        catch (Exception problem) when (!stop.IsCancellationRequested)
        {
            joinIn.AgentSaidNothing(Now);
            await diary.WriteAsync(problem);
            await speaker.TrySayingAsync(services.Words.CannotThink, asked, stop);
        }
    }

    public Task HandleAsync(ReplyToSay toSay, CancellationToken stop)
    {
        return toSay.Reply.Kind switch
        {
            ReplyKind.Asks => AskFirstAsync(toSay, stop),
            ReplyKind.Fails => SayItCannotThinkAsync(toSay, stop),
            _ => SayOrKeepQuietAsync(toSay, stop),
        };
    }

    private Task AskFirstAsync(ReplyToSay toSay, CancellationToken stop)
    {
        joinIn.Reset();
        return pending.AskAsync(toSay.Reply.Question!, toSay.Asked, toSay.ByItself, stop);
    }

    private async Task SayItCannotThinkAsync(ReplyToSay toSay, CancellationToken stop)
    {
        joinIn.AgentSaidNothing(Now);
        await diary.WriteAsync(DiaryKind.WentWrong, toSay.Reply.Text, toSay.Asked.Message.From, toSay.Reply.Run);
        await speaker.TrySayingAsync(services.Words.CannotThink, toSay.Asked, stop);
    }

    private async Task SayOrKeepQuietAsync(ReplyToSay toSay, CancellationToken stop)
    {
        bool isSilent = SilentAnswer.IsSilent(toSay.Reply.Text);
        bool mayKeepQuiet = toSay.ByItself || toSay.Asked.Wants != Wants.AnAnswer;
        if (isSilent && mayKeepQuiet)
        {
            joinIn.AgentSaidNothing(Now);
            await diary.WriteAsync(DiaryKind.SaidNothing, string.Empty, null, toSay.Reply.Run);
            return;
        }

        Person person = toSay.Asked.Message.From;
        string text = isSilent ? services.Words.NoAnswer : toSay.Reply.Text;
        await speaker.SayAsync(text, toSay.Asked, stop);
        joinIn.AgentSpoke(person.Id, toSay.ByItself, Now);
        await diary.WriteAsync(toSay.ByItself ? DiaryKind.JoinedIn : DiaryKind.Answered, toSay.Reply.Text, person, toSay.Reply.Run);
    }
}
