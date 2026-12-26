using HiveBot.Channels;
using HiveBot.DiscordNet.Lines;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Hive;
using HiveBot.Settings;
using HiveBot.Speaking;
using HiveBot.Talking;
using HiveBot.Tests.Stage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PretendDiscord;
using PretendDiscord.World;

namespace HiveBot.DiscordNet.Tests.Stage;

public sealed class DiscordStage : IAsyncDisposable
{
    private readonly TestFolder folder = new TestFolder();
    private readonly PretendServer server;

    private DiscordStage(PretendServer server, bool begins)
    {
        this.server = server;
        ServiceCollection services = new ServiceCollection();
        services.AddLogging((ILoggingBuilder log) => log.SetMinimumLevel(LogLevel.Debug).AddProvider(Log));
        services.AddBotCore(folder.FullName);
        services.AddDiscord(folder.FullName, new WhereDiscordIs(server.Api, server.Live));
        services.AddCommands<TestCommands>();
        services.AddSingleton<TimeProvider>(Time);
        services.AddSingleton<IHive>(new PatientHive(Hive, Time));
        services.AddSingleton<IPlaces, DiscordPlaces>();
        services.AddSingleton<ISeal, PretendSeal>();
        services.AddSingleton<IAgentPictures, OwnPictures>();
        Services = services.BuildServiceProvider(true);
    }

    public ServiceProvider Services { get; }

    public TestTime Time { get; } = new TestTime();

    public PretendHive Hive { get; } = new PretendHive();

    public LogBook Log { get; } = new LogBook();

    public Town Town => server.Town;

    public Member Mira => Town.Servers[0].Members[0];

    public Member Jeff => Town.Servers[0].Members[1];

    public Member Kofi => Town.Servers[0].Members[2];

    public Room Kitchen => RoomCalled("kitchen");

    public DiscordLine Line => Get<DiscordLine>();

    public static async Task<DiscordStage> StartAsync(bool connects = true)
    {
        DiscordStage stage = new DiscordStage(await PretendServer.StartAsync(MadeUpTown.Build()), connects);
        await stage.Services.OpenBooksAsync(CancellationToken.None);
        await stage.Get<OwnFaces>().OpenAsync(CancellationToken.None);
        if (connects)
        {
            await stage.ConnectAsync();
        }

        return stage;
    }

    public TService Get<TService>() where TService : notnull
    {
        return Services.GetRequiredService<TService>();
    }

    public Room RoomCalled(string name)
    {
        return Town.Servers[0].Rooms.First((Room one) => one.Name == name);
    }

    public async Task ConnectAsync()
    {
        await Line.UseAsync(Town.Token);
        await UntilAsync(() => Line.State.Status == DiscordStatus.On && Town.CommandsSent > 0);
    }

    public Task UseAsync(Room room, SpeakWay way, bool listens = false)
    {
        ChannelSettings settings = new ChannelSettings(room.Id, room.Name, "raven", way);
        return Get<ChannelBook>().SaveAsync(settings with { ListensAlong = listens }, CancellationToken.None);
    }

    public async Task<IReadOnlyList<Post>> BotSaysAsync(int posts)
    {
        await UntilAsync(() => FromTheBot().Count >= posts);
        await Task.Delay(60);
        Assert.Equal(posts, FromTheBot().Count);
        return FromTheBot();
    }

    public async Task UntilAsync(Func<bool> isTrue)
    {
        for (int tries = 0; !isTrue(); tries += 1)
        {
            if (tries == 1000)
            {
                throw new TimeoutException("This did not happen.\n" + Log.Text);
            }

            await Task.Delay(10);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await Get<DeskRoom>().CloseAsync();
        await Services.DisposeAsync();
        await server.DisposeAsync();
        await folder.DisposeAsync();
    }

    private IReadOnlyList<Post> FromTheBot()
    {
        return [.. Town.Posts.Where((Post post) => Town.Servers[0].Members.All((Member one) => one.Id != post.Author))];
    }
}
