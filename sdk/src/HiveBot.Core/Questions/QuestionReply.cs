namespace HiveBot.Questions;

public sealed record QuestionReply(Guid Question, Person By, bool IsYes, string? Words)
{
    public static QuestionReply Yes(Guid question, Person by)
    {
        return new QuestionReply(question, by, true, null);
    }

    public static QuestionReply No(Guid question, Person by)
    {
        return new QuestionReply(question, by, false, null);
    }

    public static QuestionReply Say(Guid question, Person by, string words)
    {
        return new QuestionReply(question, by, false, words);
    }
}
