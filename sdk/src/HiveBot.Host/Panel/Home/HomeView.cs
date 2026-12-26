using HiveBot.Host.Connections;
using HiveBot.Host.Panel.Agents;
using HiveBot.Host.Panel.Channels;

namespace HiveBot.Host.Panel.Home;

public sealed record HomeView(
    DiscordView Discord,
    HiveState Hive,
    CountsView Today,
    int OpenQuestions,
    IReadOnlyList<ChannelView> Channels,
    IReadOnlyList<AgentCard> Agents,
    IReadOnlyList<DiaryView> Diary);
