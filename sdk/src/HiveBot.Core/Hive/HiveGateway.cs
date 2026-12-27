using System.Net;
using Hive.Client;
using Hive.Contracts.Agents;
using Hive.Contracts.Channels;
using Hive.Contracts.Conversations;
using Hive.Contracts.Runs;
using Hive.Contracts.Runs.Events;
using HiveBot.Ids;
using HiveBot.Listening;
using HiveBot.Questions;
using HiveBot.Tools;

namespace HiveBot.Hive;

public sealed class HiveGateway(ToolRegistry tools, QuestionWriter questions, BotTiming timing) : IHive
{
    private HiveClient? client;

    public bool IsConnected => client is not null;

    private HiveClient Client => client ?? throw new NoHiveException();

    public void Connect(Uri address, string key)
    {
        client = new HiveClient(address, key);
    }

    public void Disconnect()
    {
        client = null;
    }

    public Task<AgentReply> AskAsync(AgentAsk ask, CancellationToken stop)
    {
        HiveRun run = Prepare(ask);
        Talk talk = new Talk(ask.Message.From, ask.Message.Place);
        return FinishAsync(run, ask.Agent, talk, stop);
    }

    public async Task<AgentReply> AnswerAsync(OpenQuestion question, QuestionReply reply, CancellationToken stop)
    {
        RunAnswer answer = AnswerWriter.Write(question, reply);
        await UnlessItIsOverAsync(Client.AnswerAsync(question.Wait.Run, question.Wait.Token, answer, stop));
        return await FollowAsync(question, stop);
    }

    public Task<AgentReply> FollowAsync(OpenQuestion question, CancellationToken stop)
    {
        HiveRun run = Client.Follow(question.Wait.Run);
        return FinishAsync(run, question.Agent, question.Talk, stop);
    }

    public async Task<bool> StillWaitsAsync(OpenQuestion question, CancellationToken stop)
    {
        RunView run = await Client.ShowRunAsync(question.Wait.Run, stop);
        if (run.Status != RunStatuses.Waiting || run.Waits is null)
        {
            return false;
        }

        return run.Waits.Any((WaitView wait) => wait.Id == question.Wait.Id);
    }

    public Task WithdrawAsync(OpenQuestion question, CancellationToken stop)
    {
        return UnlessItIsOverAsync(Client.CancelRunAsync(question.Wait.Run, stop));
    }

    public Task HearAsync(AgentId agent, Place place, IReadOnlyList<HeardMessage> heard, CancellationToken stop)
    {
        IReadOnlyList<SaidLine> lines = [.. heard.Select(ToSaidLine)];
        return Client.HearAsync(agent.Text, ChannelOf(place), lines, place.HeardBy, stop);
    }

    public Task<bool> ForgetAsync(AgentId agent, PersonId person, CancellationToken stop)
    {
        return Client.ForgetPersonAsync(agent.Text, person.Text, stop);
    }

    public Task<IReadOnlyList<AgentView>> ListAgentsAsync(CancellationToken stop)
    {
        return Client.ListAgentsAsync(stop);
    }

    public Task<byte[]?> ReadPictureAsync(AgentId agent, CancellationToken stop)
    {
        return Client.ReadPictureAsync(agent.Text, stop);
    }

    public Task<AgentView> AddAgentAsync(NewAgentRequest wish, CancellationToken stop)
    {
        return Client.AddAgentAsync(wish, stop);
    }

    private static string ChannelOf(Place place)
    {
        return place.Kind == PlaceKind.Practice ? place.Id.Text : $"discord-{place.Id}";
    }

    private static SaidLine ToSaidLine(HeardMessage message)
    {
        SaidLine line = new SaidLine();
        line.User = message.From.Id.Text;
        line.Name = message.From.Name;
        line.Text = message.Text;
        line.At = message.At;
        return line;
    }

    private static async Task UnlessItIsOverAsync(Task change)
    {
        try
        {
            await change;
        }
        catch (HiveRefusedException refused) when (refused.Status == HttpStatusCode.Conflict)
        {
        }
    }

    private HiveRun Prepare(AgentAsk ask)
    {
        HeardMessage message = ask.Message;
        HiveRun run = Client.Start(ask.Agent.Text, message.Text);
        run.User = message.From.Id.Text;
        run.Name = message.From.Name;
        run.Note = ask.Note;
        run.Groups = message.Place.HeardBy;
        run.WaitHours = timing.WaitHours;
        if (message.Place.IsPrivate)
        {
            run.Conversation = ConversationWords.Latest;
        }
        else
        {
            run.Channel = ChannelOf(message.Place);
        }

        return run;
    }

    private async Task<AgentReply> FinishAsync(HiveRun run, AgentId agent, Talk talk, CancellationToken stop)
    {
        await using ToolSession session = tools.Open(agent, talk);
        session.GiveTo(run);
        RunResult result = await run.FinishAsync(stop);
        if (result.Status == RunStatuses.Completed)
        {
            string text = ApprovalNote.RemoveFrom(result.Text ?? string.Empty);
            return AgentReply.Says(text, result.Run);
        }

        if (result.Status == RunStatuses.Waiting)
        {
            RunView waiting = await Client.ShowRunAsync(result.Run, stop);
            return AgentReply.Asks(questions.Write(waiting, agent, talk));
        }

        string why = result.Problem ?? result.Reason ?? result.Status;
        return AgentReply.Fails(why, result.Run);
    }
}
