using HiveBot.Host.Connections;
using HiveBot.Host.Panel.Agents;
using HiveBot.Host.Panel.Channels;
using HiveBot.Questions;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Home;

[ApiController]
[Route("api")]
public sealed class HomeController(
    DiscordViewMaker discord,
    HiveConnection hive,
    DiaryPages diary,
    QuestionStore questions,
    ChannelViewMaker channels,
    AgentCardMaker agents) : ControllerBase
{
    private const int EntriesOnHome = 12;
    private const int EntriesAtOnce = 50;

    [HttpGet("home")]
    public HomeView Show()
    {
        return new HomeView(
            discord.Read(),
            hive.State,
            diary.CountToday(),
            questions.All.Count,
            channels.Read(),
            agents.Read(),
            diary.ReadLatest(EntriesOnHome));
    }

    [HttpGet("diary")]
    public IReadOnlyList<DiaryView> List(long? before)
    {
        return before is null ? diary.ReadLatest(EntriesAtOnce) : diary.ReadBefore(before.Value, EntriesAtOnce);
    }
}
