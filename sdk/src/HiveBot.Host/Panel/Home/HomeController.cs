using HiveBot.Channels;
using HiveBot.Diaries;
using HiveBot.DiscordNet.Lines;
using HiveBot.DiscordNet.Servers;
using HiveBot.Hive;
using HiveBot.Host.Connections;
using HiveBot.Host.Panel.Agents;
using HiveBot.Host.Panel.Channels;
using HiveBot.Questions;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Home;

[ApiController]
[Route("api")]
public sealed class HomeController(
    BotConnections connections, DiscordLine discord, ServerMap servers, ChannelBook channels, AgentCards cards, KnownAgents agents, Diary diary, QuestionBook questions, TimeProvider time) : ControllerBase
{
    private const int EntriesOnHome = 12;
    private const int EntriesAtOnce = 50;

    private static readonly TimeSpan ADay = TimeSpan.FromDays(1);

    [HttpGet("home")]
    public HomeView Show()
    {
        BotCard? bot = connections.Bot;
        DiscordState state = discord.State;
        DiscordView view = new DiscordView(state.Status, state.Problem, bot?.Name, bot?.PictureUrl, bot?.InviteLink, bot?.SettingsLink, servers.Read().Count);
        IReadOnlyList<DiaryEntry> today = [.. diary.All.Where((DiaryEntry one) => time.GetUtcNow() - one.At < ADay)];
        CountsView counts = new CountsView(Count(today, DiaryKind.Answered), Count(today, DiaryKind.JoinedIn), Count(today, DiaryKind.WentWrong));
        IReadOnlyList<ChannelView> places = [.. channels.All.Select(ChannelView.Of)];
        return new HomeView(view, connections.Hive, counts, questions.All.Count, places, cards.Read(), Read(null, EntriesOnHome));
    }

    [HttpGet("diary")]
    public IReadOnlyList<DiaryView> List(long? before)
    {
        return Read(before, EntriesAtOnce);
    }

    private static int Count(IReadOnlyList<DiaryEntry> entries, DiaryKind kind)
    {
        return entries.Where((DiaryEntry one) => one.Kind == kind).Sum((DiaryEntry one) => one.Times);
    }

    private IReadOnlyList<DiaryView> Read(long? before, int most)
    {
        return [.. diary.All.Reverse().Where((DiaryEntry one) => before is null || one.Number < before).Take(most).Select(Describe)];
    }

    private DiaryView Describe(DiaryEntry entry)
    {
        return new DiaryView(
            entry.Number,
            entry.At,
            entry.Kind,
            entry.Text,
            entry.Place,
            entry.PlaceName,
            entry.Agent is null ? null : agents.NameOf(entry.Agent),
            entry.Person,
            entry.Times,
            entry.Run is Guid run && entry.Agent is not null ? agents.PageOf(entry.Agent, run) : null);
    }
}
