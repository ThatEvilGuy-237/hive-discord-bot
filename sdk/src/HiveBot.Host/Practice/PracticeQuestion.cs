namespace HiveBot.Host.Practice;

public sealed record PracticeQuestion(Guid Id, bool IsYesOrNo, IReadOnlyList<string> Choices, string? Outcome);
