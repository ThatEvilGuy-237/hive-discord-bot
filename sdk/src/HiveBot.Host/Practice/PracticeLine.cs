namespace HiveBot.Host.Practice;

public sealed record PracticeLine(string Name, string Text)
{
    public int Number { get; init; }

    public bool IsAgent { get; init; }

    public bool IsCommand { get; init; }

    public bool IsOnlyForYou { get; init; }

    public PracticeQuestion? Question { get; init; }

    public PracticeLine Answered(string outcome)
    {
        return this with { Question = Question! with { Outcome = outcome } };
    }
}
