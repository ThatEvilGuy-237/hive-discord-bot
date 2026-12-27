using HiveBot.Host.Practice;
using HiveBot.Questions;

namespace HiveBot.Host.Panel.Practice;

public sealed class PracticeAnswers(AnswerReceiver answers)
{
    public void Give(Guid question, PracticeAnswer answer)
    {
        Person person = PracticePeople.Get(answer.Person ?? string.Empty);
        string? refusal = answers.TakeOrRefuse(MakeReply(question, answer, person), PracticePeople.CallerOf(person));
        if (refusal is not null)
        {
            throw new PanelRefusedException(refusal);
        }
    }

    private static QuestionReply MakeReply(Guid question, PracticeAnswer answer, Person person)
    {
        if (answer.Words is not null)
        {
            return QuestionReply.Say(question, person, answer.Words);
        }

        return answer.IsYes ? QuestionReply.Yes(question, person) : QuestionReply.No(question, person);
    }
}
