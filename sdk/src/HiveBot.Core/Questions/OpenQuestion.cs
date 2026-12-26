namespace HiveBot.Questions;

public sealed record OpenQuestion(Guid Id, Guid Run, string Wait, string Token, string Agent, Place Place, Person Asker, string Text, DateTimeOffset AskedAt)
{
    public bool IsYesOrNo { get; init; }

    public IReadOnlyList<string> Choices { get; init; } = [];

    public string? MessageId { get; init; }
}
