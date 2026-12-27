using HiveBot.Speaking;
using HiveBot.Talking;

namespace HiveBot.Questions;

public sealed class QuestionDesk(QuestionStore openQuestions, DeskRoom desks, BotWords words)
{
    public AnswerRule Rule { get; set; } = AnswerRule.Usual;

    public string? Refuse(Guid id, Caller caller)
    {
        OpenQuestion? question = openQuestions.Find(id);
        if (question is null || desks.Of(question.Place).HasReply)
        {
            return words.AlreadyAnswered;
        }

        if (Rule.Allows(question, caller))
        {
            return null;
        }

        return SayForWhomItIs(question);
    }

    public string? Answer(QuestionReply reply, Caller caller)
    {
        string? refusal = Refuse(reply.Question, caller);
        if (refusal is not null)
        {
            return refusal;
        }

        OpenQuestion? question = openQuestions.Find(reply.Question);
        bool isTaken = question is not null && desks.Of(question.Place).TakesReply(reply);
        return isTaken ? null : words.AlreadyAnswered;
    }

    private string SayForWhomItIs(OpenQuestion question)
    {
        if (Rule.Who == WhoAnswers.OneRole)
        {
            return words.NotForYourRole.Fill("name", Rule.RoleName ?? string.Empty);
        }

        return words.NotForYou.Fill("name", question.Asker.Name);
    }
}
