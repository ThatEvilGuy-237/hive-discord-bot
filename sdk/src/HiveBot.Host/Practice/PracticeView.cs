using HiveBot.Channels;

namespace HiveBot.Host.Practice;

public sealed record PracticeView(
    string? Agent,
    SpeakWay Way,
    IReadOnlyList<string> People,
    IReadOnlyList<PracticeLine> Lines,
    bool IsTyping);
