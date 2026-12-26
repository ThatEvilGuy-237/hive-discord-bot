using Hive.Contracts.Agents;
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

    Task HearAsync(string agent, Place place, IReadOnlyList<HeardMessage> heard, CancellationToken stop);

    Task<bool> ForgetAsync(string agent, string person, CancellationToken stop);

    Task<IReadOnlyList<AgentView>> ListAgentsAsync(CancellationToken stop);

    Task<byte[]?> ReadPictureAsync(string agent, CancellationToken stop);

    Task<AgentView> AddAgentAsync(NewAgentRequest wish, CancellationToken stop);
}
