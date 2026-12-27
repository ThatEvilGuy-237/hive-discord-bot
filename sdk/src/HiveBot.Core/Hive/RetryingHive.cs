using Hive.Client;
using Hive.Contracts.Agents;
using HiveBot.Ids;
using HiveBot.Listening;
using HiveBot.Questions;

namespace HiveBot.Hive;

public sealed class RetryingHive(IHive hive, TimeProvider time) : IHive
{
    private const string Busy = "busy";

    private static readonly TimeSpan[] Pauses = [TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(10)];

    public bool IsConnected => hive.IsConnected;

    public Task<AgentReply> AskAsync(AgentAsk ask, CancellationToken stop)
    {
        return TryAsync(() => hive.AskAsync(ask, stop), stop);
    }

    public Task<AgentReply> AnswerAsync(OpenQuestion question, QuestionReply reply, CancellationToken stop)
    {
        return TryAsync(() => hive.AnswerAsync(question, reply, stop), stop);
    }

    public Task<AgentReply> FollowAsync(OpenQuestion question, CancellationToken stop)
    {
        return TryAsync(() => hive.FollowAsync(question, stop), stop);
    }

    public Task<bool> StillWaitsAsync(OpenQuestion question, CancellationToken stop)
    {
        return hive.StillWaitsAsync(question, stop);
    }

    public Task WithdrawAsync(OpenQuestion question, CancellationToken stop)
    {
        return hive.WithdrawAsync(question, stop);
    }

    public Task HearAsync(AgentId agent, Place place, IReadOnlyList<HeardMessage> heard, CancellationToken stop)
    {
        return hive.HearAsync(agent, place, heard, stop);
    }

    public Task<bool> ForgetAsync(AgentId agent, PersonId person, CancellationToken stop)
    {
        return hive.ForgetAsync(agent, person, stop);
    }

    public Task<IReadOnlyList<AgentView>> ListAgentsAsync(CancellationToken stop)
    {
        return hive.ListAgentsAsync(stop);
    }

    public Task<byte[]?> ReadPictureAsync(AgentId agent, CancellationToken stop)
    {
        return hive.ReadPictureAsync(agent, stop);
    }

    public Task<AgentView> AddAgentAsync(NewAgentRequest wish, CancellationToken stop)
    {
        return hive.AddAgentAsync(wish, stop);
    }

    private async Task<AgentReply> TryAsync(Func<Task<AgentReply>> ask, CancellationToken stop)
    {
        for (int tries = 0; ; tries += 1)
        {
            try
            {
                return await ask();
            }
            catch (HiveRefusedException refused) when (refused.Reason == Busy && tries < Pauses.Length)
            {
                await Task.Delay(Pauses[tries], time, stop);
            }
            catch (Exception problem) when (problem is HiveRefusedException or HiveUnreachableException or NoHiveException)
            {
                return AgentReply.Fails(problem.Message);
            }
        }
    }
}
