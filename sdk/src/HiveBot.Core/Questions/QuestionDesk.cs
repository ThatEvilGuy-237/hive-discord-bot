using HiveBot.Speaking;
using HiveBot.Talking;

namespace HiveBot.Questions;

public sealed class QuestionDesk(QuestionBook book, DeskRoom desks, BotWords words)
{
    public AnswerRule Rule { get; set; } = AnswerRule.Usual;

    public string? Refuse(Guid id, Caller caller)
    {
        OpenQuestion? question = book.Find(id);
        if (question is null || desks.Of(question.Place).HasReply)
        {
            return words.AlreadyAnswered;
        }

        if (Rule.Allows(question, caller))
        {
            return null;
        }

        return Rule.Who == WhoAnswers.OneRole
            ? BotWords.Fill(words.NotForYourRole, Rule.RoleName ?? string.Empty)
            : BotWords.Fill(words.NotForYou, question.Asker.Name);
    }

    public string? Answer(QuestionReply reply, Caller caller)
    {
        if (Refuse(reply.Question, caller) is string refusal)
        {
            return refusal;
        }

        OpenQuestion? question = book.Find(reply.Question);
        return question is not null && desks.Of(question.Place).TakesReply(reply) ? null : words.AlreadyAnswered;
    }
}
