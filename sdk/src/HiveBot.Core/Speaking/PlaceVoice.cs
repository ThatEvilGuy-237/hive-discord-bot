using HiveBot.Diaries;
using HiveBot.Hive;

namespace HiveBot.Speaking;

public sealed class PlaceVoice(
    PlaceNotes notes,
    DeskHelp help,
    PlaceDiary diary,
    LookTimes looks,
    PlaceMatter matter,
    RoomVoice voice)
{
    private DateTimeOffset Now => help.Time.GetUtcNow();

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

            await TakeAsync(new HeardReply(reply, asked, byItself), stop);
        }
        catch (Exception problem) when (!stop.IsCancellationRequested)
        {
            looks.SaysNothing(Now);
            await diary.WriteAsync(problem);
            await voice.TrySayingAsync(help.Words.CannotThink, asked, stop);
        }
    }

    public Task TakeAsync(HeardReply heard, CancellationToken stop)
    {
        return heard.Reply.Kind switch
        {
            ReplyKind.Asks => AskFirstAsync(heard, stop),
            ReplyKind.Fails => SayItCannotThinkAsync(heard, stop),
            _ => SayOrKeepQuietAsync(heard, stop),
        };
    }

    private Task AskFirstAsync(HeardReply heard, CancellationToken stop)
    {
        looks.BeginAgain();
        return matter.AskAsync(heard.Reply.Question!, heard.Asked, heard.ByItself, stop);
    }

    private async Task SayItCannotThinkAsync(HeardReply heard, CancellationToken stop)
    {
        looks.SaysNothing(Now);
        await diary.WriteAsync(DiaryKind.WentWrong, heard.Reply.Text, heard.Asked.Message.From, heard.Reply.Run);
        await voice.TrySayingAsync(help.Words.CannotThink, heard.Asked, stop);
    }

    private async Task SayOrKeepQuietAsync(HeardReply heard, CancellationToken stop)
    {
        bool isSilent = Silence.Is(heard.Reply.Text);
        bool mayKeepQuiet = heard.ByItself || heard.Asked.Wants != Wants.AnAnswer;
        if (isSilent && mayKeepQuiet)
        {
            looks.SaysNothing(Now);
            await diary.WriteAsync(DiaryKind.SaidNothing, string.Empty, null, heard.Reply.Run);
            return;
        }

        Person person = heard.Asked.Message.From;
        string text = isSilent ? help.Words.NoAnswer : heard.Reply.Text;
        await voice.SayAsync(text, heard.Asked, stop);
        looks.Speaks(person.Id, heard.ByItself, Now);
        await diary.WriteAsync(heard.ByItself ? DiaryKind.JoinedIn : DiaryKind.Answered, heard.Reply.Text, person, heard.Reply.Run);
    }
}
