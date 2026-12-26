using HiveBot.Channels;
using HiveBot.Commands;
using HiveBot.Diaries;
using HiveBot.Hive;
using HiveBot.Listening;
using HiveBot.Questions;
using HiveBot.Speaking;
using HiveBot.Talking;
using HiveBot.Tools;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace HiveBot;

public static class CoreServices
{
    public const string Engine = "engine";

    private const string OwnFolder = "own";

    public static IServiceCollection AddBotCore(this IServiceCollection services, string folder)
    {
        BotShelf engine = new BotShelf(folder);
        services.AddKeyedSingleton(Engine, engine);
        services.AddSingleton(new BotShelf(Path.Combine(folder, OwnFolder)));
        services.AddSingleton(new ChannelBook(engine));
        services.AddSingleton(new LeftOutBook(engine));
        services.AddSingleton(new QuestionBook(engine));
        services.AddSingleton((IServiceProvider all) => new Diary(engine, all.GetRequiredService<TimeProvider>(), all.GetRequiredService<ILogger<Diary>>()));
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<BotWords>();
        services.AddSingleton<Manners>();
        services.AddSingleton<KnownAgents>();
        services.AddSingleton<ToolKit>();
        services.AddSingleton<CommandBook>();
        services.AddSingleton<QuestionWriter>();
        services.AddSingleton<HiveLine>();
        services.AddSingleton<IHive>((IServiceProvider all) => new PatientHive(all.GetRequiredService<HiveLine>(), all.GetRequiredService<TimeProvider>()));
        services.AddSingleton((IServiceProvider all) => new Lazy<IPlaces>(all.GetRequiredService<IPlaces>));
        services.AddSingleton<DeskHelp>();
        services.AddSingleton<DeskRoom>();
        services.AddSingleton<Listener>();
        services.AddSingleton<QuestionDesk>();
        services.AddScoped<CurrentTalk>();
        services.AddScoped((IServiceProvider all) => all.GetRequiredService<CurrentTalk>().Talk);
        services.AddScoped<AgentDoor>();
        return services.AddCommands<StandardCommands>();
    }

    public static IServiceCollection AddCommands<TCommands>(this IServiceCollection services) where TCommands : class
    {
        services.AddScoped<TCommands>();
        return services.AddSingleton(new CommandSet(typeof(TCommands)));
    }

    public static IServiceCollection AddTools<TTools>(this IServiceCollection services, params string[] onlyFor) where TTools : class
    {
        services.AddScoped<TTools>();
        return services.AddSingleton(new ToolBox(typeof(TTools), onlyFor));
    }

    public static async Task OpenBooksAsync(this IServiceProvider all, CancellationToken stop)
    {
        await all.GetRequiredService<ChannelBook>().OpenAsync(stop);
        await all.GetRequiredService<LeftOutBook>().OpenAsync(stop);
        await all.GetRequiredService<QuestionBook>().OpenAsync(stop);
        await all.GetRequiredService<Diary>().OpenAsync(stop);
    }
}
