using System.Net;
using Hive.Client;
using Hive.Contracts.Agents;
using Hive.Contracts.Channels;
using Hive.Contracts.Conversations;
using Hive.Contracts.Runs;
using Hive.Contracts.Runs.Events;
using HiveBot.Listening;
using HiveBot.Questions;
using HiveBot.Tools;

namespace HiveBot.Hive;

public sealed class HiveLine(ToolKit tools, QuestionWriter writer, Manners manners) : IHive
{
    private const string PracticeChannel = "practice";
    private const int ShortestWait = 1;
    private const int LongestWait = 24;
    private const string NoteOfAYes = "\n\nA person approved this:";

    private HiveClient? client;

    public bool IsConnected => client is not null;

    private HiveClient Client => client ?? throw new NoHiveException();

    public void Use(Uri address, string key)
    {
        client = new HiveClient(address, key);
    }

    public void HangUp()
    {
        client = null;
    }

    public Task<AgentReply> AskAsync(AgentAsk ask, CancellationToken stop)
    {
        HeardMessage message = ask.Message;
        HiveRun run = Client.Start(ask.Agent, message.Text);
        run.User = message.From.Id;
        run.Name = message.From.Name;
        run.Note = ask.Note;
        run.Groups = message.Place.HeardBy;
        run.WaitHours = Math.Clamp((int)Math.Ceiling(manners.WaitForAnAnswer.TotalHours), ShortestWait, LongestWait);
        if (message.Place.IsPrivate)
        {
            run.Conversation = ConversationWords.Latest;
        }
        else
        {
            run.Channel = ChannelOf(message.Place);
        }

        return FinishAsync(run, ask.Agent, new Talk(message.From, message.Place), stop);
    }

    public async Task<AgentReply> AnswerAsync(OpenQuestion question, QuestionReply reply, CancellationToken stop)
    {
        try
        {
            await Client.AnswerAsync(question.Run, question.Token, writer.AnswerOf(question, reply), stop);
        }
        catch (HiveRefusedException late) when (late.Status == HttpStatusCode.Conflict)
        {
        }

        return await FollowAsync(question, stop);
    }

    public Task<AgentReply> FollowAsync(OpenQuestion question, CancellationToken stop)
    {
        return FinishAsync(Client.Follow(question.Run), question.Agent, new Talk(question.Asker, question.Place), stop);
    }

    public async Task<bool> StillWaitsAsync(OpenQuestion question, CancellationToken stop)
    {
        RunView run = await Client.ShowRunAsync(question.Run, stop);
        return run.Status == RunStatuses.Waiting && (run.Waits ?? []).Any((WaitView wait) => wait.Id == question.Wait);
    }

    public async Task WithdrawAsync(OpenQuestion question, CancellationToken stop)
    {
        try
        {
            await Client.CancelRunAsync(question.Run, stop);
        }
        catch (HiveRefusedException over) when (over.Status == HttpStatusCode.Conflict)
        {
        }
    }

    public Task HearAsync(string agent, Place place, IReadOnlyList<HeardMessage> heard, CancellationToken stop)
    {
        List<SaidLine> lines = [];
        foreach (HeardMessage message in heard)
        {
            SaidLine line = new SaidLine();
            line.User = message.From.Id;
            line.Name = message.From.Name;
            line.Text = message.Text;
            line.At = message.At;
            lines.Add(line);
        }

        return Client.HearAsync(agent, ChannelOf(place), lines, place.HeardBy, stop);
    }

    public Task<bool> ForgetAsync(string agent, string person, CancellationToken stop)
    {
        return Client.ForgetPersonAsync(agent, person, stop);
    }

    public Task<IReadOnlyList<AgentView>> ListAgentsAsync(CancellationToken stop)
    {
        return Client.ListAgentsAsync(stop);
    }

    public Task<byte[]?> ReadPictureAsync(string agent, CancellationToken stop)
    {
        return Client.ReadPictureAsync(agent, stop);
    }

    public Task<AgentView> AddAgentAsync(NewAgentRequest wish, CancellationToken stop)
    {
        return Client.AddAgentAsync(wish, stop);
    }

    private static string WithoutNote(string text)
    {
        int at = text.LastIndexOf(NoteOfAYes, StringComparison.Ordinal);
        return at < 0 ? text : text[..at];
    }

    private static string ChannelOf(Place place)
    {
        return place.Kind == PlaceKind.Practice ? PracticeChannel : $"discord-{place.Id}";
    }

    private async Task<AgentReply> FinishAsync(HiveRun run, string agent, Talk talk, CancellationToken stop)
    {
        await using ToolHands hands = tools.Open(agent, talk);
        hands.GiveTo(run);
        RunResult result = await run.FinishAsync(stop);
        return result.Status switch
        {
            RunStatuses.Completed => AgentReply.Says(WithoutNote(result.Text ?? string.Empty), result.Run),
            RunStatuses.Waiting => AgentReply.Asks(writer.Write(await Client.ShowRunAsync(result.Run, stop), agent, talk)),
            _ => AgentReply.Fails(result.Problem ?? result.Reason ?? result.Status, result.Run),
        };
    }
}
