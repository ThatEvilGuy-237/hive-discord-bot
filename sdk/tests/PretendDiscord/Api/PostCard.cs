namespace PretendDiscord.Api;

public sealed record PostCard(string Room, string Author, string Content, string? AnswerTo, IReadOnlyList<string> Buttons);
