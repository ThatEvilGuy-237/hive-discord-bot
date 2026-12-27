using HiveBot.Context;
using HiveBot.Speaking;
using HiveBot.Texts;

namespace HiveBot.Questions;

public sealed class AnswerReceiver(QuestionStore openQuestions, PlaceWorkers workers, BotWords words)
{
    public AnswerRule Rule { get; set; } = AnswerRule.Usual;

    public string? FindRefusal(Guid id, Caller caller)
    {
        OpenQuestion? question = openQuestions.Find(id);
        if (question is null || workers.Of(question.Place).HasReply)
        {
            return words.AlreadyAnswered;
        }

        if (Rule.Allows(question, caller))
        {
            return null;
        }

        return SayForWhomItIs(question);
    }

    public string? TakeOrRefuse(QuestionReply reply, Caller caller)
    {
        string? refusal = FindRefusal(reply.Question, caller);
        if (refusal is not null)
        {
            return refusal;
        }

        OpenQuestion? question = openQuestions.Find(reply.Question);
        bool isTaken = question is not null && workers.Of(question.Place).TryTakeReply(reply);
        return isTaken ? null : words.AlreadyAnswered;
    }

    private string SayForWhomItIs(OpenQuestion question)
    {
        if (Rule.Who == WhoAnswers.OneRole)
        {
            return words.NotForYourRole.Fill(Mark.Name, Rule.RoleName ?? string.Empty);
        }

        return words.NotForYou.Fill(Mark.Name, question.Asker.Name);
    }
}
