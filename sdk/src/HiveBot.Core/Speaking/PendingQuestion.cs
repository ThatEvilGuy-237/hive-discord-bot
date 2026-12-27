using HiveBot.Questions;

namespace HiveBot.Speaking;

public sealed class PendingQuestion(OpenQuestion question, WaitingMessage? asked, bool byItself)
{
    private readonly HashSet<WaitingMessage> told = [];

    public OpenQuestion Question { get; } = question;

    public WaitingMessage? Asked { get; } = asked;

    public bool ByItself { get; } = byItself;

    public QuestionReply? Reply { get; set; }

    public bool IsDropped { get; set; }

    public DateTimeOffset ChecksElsewhereAt { get; set; }

    public bool IsFirstTimeToTell(WaitingMessage message)
    {
        return told.Add(message);
    }
}
