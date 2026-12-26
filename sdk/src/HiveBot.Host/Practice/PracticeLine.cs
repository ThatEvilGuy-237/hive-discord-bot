namespace HiveBot.Host.Practice;

public sealed record PracticeLine(int Number, string Name, bool IsAgent, string Text)
{
    public bool IsOnlyForYou { get; init; }

    public PracticeQuestion? Question { get; init; }
}
