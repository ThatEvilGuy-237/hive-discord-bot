using System.Collections.Concurrent;
using Hive.Contracts.Agents;
using HiveBot.Hive;
using HiveBot.Ids;
using HiveBot.Listening;
using HiveBot.Questions;

namespace HiveBot.Tests.Stage;

public sealed class PretendHive : IHive
{
    private readonly ConcurrentQueue<string> happened = [];
    private readonly ConcurrentQueue<Func<AgentReply>> script = [];

    public bool IsConnected => true;

    public IReadOnlyList<string> Happened => [.. happened];

    public ConcurrentQueue<AgentAsk> Asked { get; } = [];

    public TaskCompletionSource? Hold { get; set; }

    public bool Waits { get; set; } = true;

    public void NextSays(string text)
    {
        script.Enqueue(() => AgentReply.Says(text, Guid.NewGuid()));
    }

    public void NextFails(Exception problem)
    {
        script.Enqueue(() => throw problem);
    }

    public void NextFails(string why)
    {
        script.Enqueue(() => AgentReply.Fails(why, Guid.NewGuid()));
    }

    public OpenQuestion NextAsks(Place place, Person asker, DateTimeOffset at, string text = "May I do this?", bool isYesOrNo = true)
    {
        OpenQuestion question = new OpenQuestion(Guid.NewGuid(), new HiveWait(Guid.NewGuid(), "w1", "token"), TestBot.Raven, new Talk(asker, place), text, at) with { IsYesOrNo = isYesOrNo };
        script.Enqueue(() => AgentReply.Asks(question));
        return question;
    }

    public OpenQuestion NextAsks(Place place, Person asker, DateTimeOffset at, string text, params string[] choices)
    {
        OpenQuestion question = new OpenQuestion(Guid.NewGuid(), new HiveWait(Guid.NewGuid(), "w1", "token"), TestBot.Raven, new Talk(asker, place), text, at) with { Choices = choices };
        script.Enqueue(() => AgentReply.Asks(question));
        return question;
    }

    public async Task<AgentReply> AskAsync(AgentAsk ask, CancellationToken stop)
    {
        Asked.Enqueue(ask);
        happened.Enqueue($"{ask.Message.From.Name} asks {ask.Agent}: {ask.Message.Text}");
        if (Hold is not null)
        {
            await Hold.Task.WaitAsync(stop);
        }

        return Next();
    }

    public Task<AgentReply> AnswerAsync(OpenQuestion question, QuestionReply reply, CancellationToken stop)
    {
        happened.Enqueue($"{reply.By.Name} says {(reply.Words ?? (reply.IsYes ? "yes" : "no"))}");
        return Task.FromResult(Next());
    }

    public Task<AgentReply> FollowAsync(OpenQuestion question, CancellationToken stop)
    {
        happened.Enqueue("follow");
        return Task.FromResult(Next());
    }

    public Task<bool> StillWaitsAsync(OpenQuestion question, CancellationToken stop)
    {
        return Task.FromResult(Waits);
    }

    public Task WithdrawAsync(OpenQuestion question, CancellationToken stop)
    {
        happened.Enqueue("withdraw");
        return Task.CompletedTask;
    }

    public Task HearAsync(AgentId agent, Place place, IReadOnlyList<HeardMessage> heard, CancellationToken stop)
    {
        happened.Enqueue($"{agent} hears {string.Join(" | ", heard.Select((HeardMessage message) => $"{message.From.Name}: {message.Text}"))}");
        return Task.CompletedTask;
    }

    public Task<bool> ForgetAsync(AgentId agent, PersonId person, CancellationToken stop)
    {
        happened.Enqueue($"{agent} forgets {person}");
        return Task.FromResult(true);
    }

    public Task<IReadOnlyList<AgentView>> ListAgentsAsync(CancellationToken stop)
    {
        return Task.FromResult<IReadOnlyList<AgentView>>([new AgentView("raven", "Old raven", "personal", true)]);
    }

    public Task<byte[]?> ReadPictureAsync(AgentId agent, CancellationToken stop)
    {
        return Task.FromResult<byte[]?>(null);
    }

    public Task<AgentView> AddAgentAsync(NewAgentRequest wish, CancellationToken stop)
    {
        return Task.FromResult(new AgentView("new", wish.DisplayName ?? string.Empty));
    }

    private AgentReply Next()
    {
        return script.TryDequeue(out Func<AgentReply>? next) ? next() : AgentReply.Says("Kraa.", Guid.NewGuid());
    }
}
