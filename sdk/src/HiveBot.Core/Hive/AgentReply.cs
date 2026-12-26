using HiveBot.Questions;

namespace HiveBot.Hive;

public sealed record AgentReply(ReplyKind Kind, string Text, Guid? Run)
{
    public OpenQuestion? Question { get; init; }

    public static AgentReply Says(string text, Guid run)
    {
        return new AgentReply(ReplyKind.Says, text, run);
    }

    public static AgentReply Asks(OpenQuestion question)
    {
        return new AgentReply(ReplyKind.Asks, question.Text, question.Wait.Run) with { Question = question };
    }

    public static AgentReply Fails(string why, Guid? run = null)
    {
        return new AgentReply(ReplyKind.Fails, why, run);
    }
}
