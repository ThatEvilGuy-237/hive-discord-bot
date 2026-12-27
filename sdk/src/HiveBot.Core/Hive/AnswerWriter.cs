using Hive.Client;
using HiveBot.Questions;
using HiveBot.Texts;

namespace HiveBot.Hive;

internal static class AnswerWriter
{
    public static RunAnswer Write(OpenQuestion question, QuestionReply reply)
    {
        if (!question.IsYesOrNo)
        {
            return RunAnswer.Instead(reply.Words ?? string.Empty);
        }

        if (reply.IsYes)
        {
            return RunAnswer.GoOn;
        }

        return RunAnswer.Instead(TextFiles.Read(TextFile.SaidNo).Fill(Mark.Name, reply.By.Name));
    }
}
