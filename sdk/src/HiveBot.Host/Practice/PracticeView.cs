using HiveBot.Channels;
using HiveBot.Ids;

namespace HiveBot.Host.Practice;

public sealed record PracticeView(
    AgentId? Agent,
    SpeakWay Way,
    IReadOnlyList<string> People,
    IReadOnlyList<PracticeLine> Lines,
    bool IsTyping);
