using Hive.Contracts.Agents;
using HiveBot.Ids;
using HiveBot.Listening;
using HiveBot.Questions;

namespace HiveBot.Hive;

public interface IHive
{
    bool IsConnected { get; }

    Task<AgentReply> AskAsync(AgentAsk ask, CancellationToken stop);

    Task<AgentReply> AnswerAsync(OpenQuestion question, QuestionReply reply, CancellationToken stop);

    Task<AgentReply> FollowAsync(OpenQuestion question, CancellationToken stop);

    Task<bool> StillWaitsAsync(OpenQuestion question, CancellationToken stop);

    Task WithdrawAsync(OpenQuestion question, CancellationToken stop);

    Task HearAsync(AgentId agent, Place place, IReadOnlyList<HeardMessage> heard, CancellationToken stop);

    Task<bool> ForgetAsync(AgentId agent, PersonId person, CancellationToken stop);

    Task<IReadOnlyList<AgentView>> ListAgentsAsync(CancellationToken stop);

    Task<byte[]?> ReadPictureAsync(AgentId agent, CancellationToken stop);

    Task<AgentView> AddAgentAsync(NewAgentRequest wish, CancellationToken stop);
}
