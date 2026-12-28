using HiveBot.Questions;

namespace HiveBot.Host.Settings;

public sealed record BotSettings
{
    public string? Password { get; init; }

    public string? PasswordMark { get; init; }

    public string? DiscordToken { get; init; }

    public string? HiveAddress { get; init; }

    public string? HiveKey { get; init; }

    public bool OwnFaces { get; init; }

    public bool AsksFirst { get; init; } = true;

    public AnswerRule Answers { get; init; } = AnswerRule.Usual;
}
