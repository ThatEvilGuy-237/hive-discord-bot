using HiveBot.Channels;
using HiveBot.Context;
using HiveBot.Diaries;
using HiveBot.Hive;
using HiveBot.Ids;
using HiveBot.Listening;
using HiveBot.Settings;
using HiveBot.Speaking;
using Microsoft.Extensions.DependencyInjection;

namespace HiveBot.Tests.Stage;

public sealed class TestBot : IAsyncDisposable
{
    public static readonly Person Mira = new Person(new PersonId("1"), "Mira");
    public static readonly Person Jeff = new Person(new PersonId("2"), "Jeff");
    public static readonly AgentId Raven = new AgentId("raven");
    public static readonly RoleId Cooks = new RoleId("9");
    public static readonly Place Attic = new Place(new PlaceId("77"), "attic", PlaceKind.Channel);

    private readonly TestFolder? ownFolder;
    private int messages;

    private TestBot(string? folder, Action<IServiceCollection>? more)
    {
        ownFolder = folder is null ? new TestFolder() : null;
        Folder = folder ?? ownFolder!.FullName;
        ServiceCollection services = new ServiceCollection();
        services.AddLogging();
        services.AddBotCore(Folder);
        services.AddSingleton<TimeProvider>(Time);
        services.AddSingleton<IHive>(new RetryingHive(Hive, Time));
        services.AddSingleton(Room);
        services.AddSingleton<IPlaces, PretendPlaces>();
        services.AddSingleton<ISecretProtector, PretendProtector>();
        more?.Invoke(services);
        Services = services.BuildServiceProvider(true);
    }

    public ServiceProvider Services { get; }

    public TestTime Time { get; } = new TestTime();

    public PretendHive Hive { get; } = new PretendHive();

    public PretendRoom Room { get; } = new PretendRoom();

    public IReadOnlyList<DiaryEntry> Diary => Get<Diary>().All;

    public string Folder { get; }

    public static async Task<TestBot> StartAsync(string? folder = null, Action<IServiceCollection>? more = null)
    {
        TestBot bot = new TestBot(folder, more);
        await bot.Services.LoadStoresAsync(CancellationToken.None);
        return bot;
    }

    public TService Get<TService>() where TService : notnull
    {
        return Services.GetRequiredService<TService>();
    }

    public Task UseAsync(SpeakWay way, bool listens = false, bool isOn = true, PlaceId? place = null)
    {
        ChannelSettings settings = new ChannelSettings(place ?? Attic.Id, "attic", Raven, way);
        return Get<ChannelStore>().SaveAsync(settings with { ListensAlong = listens, IsOn = isOn }, CancellationToken.None);
    }

    public string Say(Person from, string text, bool toTheAgent = false, Place? place = null)
    {
        string id = $"m{++messages}";
        Place where = place ?? Attic;
        if (Get<ChannelStore>().Find(where) is ChannelSettings settings)
        {
            HeardMessage message = new HeardMessage(where, from, text, toTheAgent, Time.GetUtcNow());
            Get<Listener>().Hear(message with { Id = new MessageId(id) }, settings, Room);
        }

        return id;
    }

    public async Task PassAsync(double seconds)
    {
        await SettleAsync();
        Time.Pass(TimeSpan.FromSeconds(seconds));
        await SettleAsync();
    }

    public async Task SaysAsync(params string[] expected)
    {
        await UntilAsync(() => Room.Said.Count >= expected.Length);
        await SettleAsync();
        Assert.Equal(expected, Room.Said);
    }

    public async Task HappensAsync(params string[] expected)
    {
        await UntilAsync(() => Hive.Happened.Count >= expected.Length);
        await SettleAsync();
        Assert.Equal(expected, Hive.Happened);
    }

    public static async Task UntilAsync(Func<bool> isTrue)
    {
        for (int tries = 0; !isTrue() && tries < 400; tries += 1)
        {
            await Task.Delay(5);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await Get<PlaceWorkers>().CloseAsync();
        await Services.DisposeAsync();
        if (ownFolder is not null)
        {
            await ownFolder.DisposeAsync();
        }
    }

    private static async Task SettleAsync()
    {
        await Task.Delay(40);
        await UntilAsync(() => ThreadPool.PendingWorkItemCount == 0);
    }
}
