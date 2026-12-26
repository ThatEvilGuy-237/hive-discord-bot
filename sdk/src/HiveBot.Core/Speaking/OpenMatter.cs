using HiveBot.Questions;

namespace HiveBot.Speaking;

public sealed class OpenMatter(OpenQuestion question, WaitingLine? asked, bool byItself)
{
    private readonly HashSet<WaitingLine> told = [];

    public OpenQuestion Question { get; } = question;

    public WaitingLine? Asked { get; } = asked;

    public bool ByItself { get; } = byItself;

    public QuestionReply? Reply { get; set; }

    public bool IsDropped { get; set; }

    public DateTimeOffset LooksElsewhereAt { get; set; }

    public bool TellsFirstTime(WaitingLine line)
    {
        return told.Add(line);
    }
}
