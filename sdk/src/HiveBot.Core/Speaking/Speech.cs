namespace HiveBot.Speaking;

public sealed record Speech(string Text, string Agent, string? AnswerTo = null);
