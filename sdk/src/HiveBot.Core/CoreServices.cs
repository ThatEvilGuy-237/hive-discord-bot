using System.Reflection;
using HiveBot.Channels;
using HiveBot.Commands;
using HiveBot.Commands.Standard;
using HiveBot.Context;
using HiveBot.Diaries;
using HiveBot.Hive;
using HiveBot.Ids;
using HiveBot.Listening;
using HiveBot.Questions;
using HiveBot.Settings;
using HiveBot.Speaking;
using HiveBot.Storage;
using HiveBot.Tools;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HiveBot;

public static class CoreServices
{
    private const string OwnFolder = "own";

    public static IServiceCollection AddBotCore(this IServiceCollection services, string folder)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton(new EngineStorage(folder));
        services.AddSingleton(new BotStorage(Path.Combine(folder, OwnFolder)));
        services.AddStores();
        services.AddHive();
        services.AddWorkers();
        services.AddCurrentTalk();
        services.AddSettings<BotTiming>("How patient it is");
        services.AddSettings<BotWords>("What the bot itself says");
        services.AddStandardCommand<AboutCommand>();
        services.AddStandardCommand<ForgetMeCommand>();
        services.AddStandardCommand<ListenAgainCommand>();
        return services;
    }

    public static IServiceCollection AddCommands<TCommands>(this IServiceCollection services) where TCommands : class
    {
        services.AddScoped<TCommands>();
        services.AddSettingsOf(typeof(TCommands));
        return services.AddSingleton(new CommandSet(typeof(TCommands)));
    }

    public static IServiceCollection AddTools<TTools>(this IServiceCollection services, params string[] onlyFor) where TTools : class
    {
        services.AddScoped<TTools>();
        services.AddSettingsOf(typeof(TTools));
        return services.AddSingleton(new ToolSet(typeof(TTools), [.. onlyFor.Select(AgentId.Of)]));
    }

    public static IServiceCollection AddSettings<TSettings>(this IServiceCollection services, string title) where TSettings : class
    {
        services.TryAddSingleton<TSettings>();
        return services.AddSingleton(new SettingsSet(typeof(TSettings), title));
    }

    public static IServiceCollection AddStore<TStore>(this IServiceCollection services) where TStore : class, IStore
    {
        services.AddSingleton<TStore>();
        return services.AddSingleton<IStore>((IServiceProvider all) => all.GetRequiredService<TStore>());
    }

    public static IServiceCollection AddChangesOf<TSource>(this IServiceCollection services) where TSource : class, IChanges
    {
        return services.AddSingleton<IChanges>((IServiceProvider all) => all.GetRequiredService<TSource>());
    }

    public static async Task LoadStoresAsync(this IServiceProvider all, CancellationToken stop)
    {
        foreach (IStore store in all.GetServices<IStore>())
        {
            await store.LoadAsync(stop);
        }
    }

    private static void AddStores(this IServiceCollection services)
    {
        services.AddStore<ChannelStore>().AddChangesOf<ChannelStore>();
        services.AddStore<CommandRuleStore>().AddChangesOf<CommandRuleStore>();
        services.AddStore<ToolSwitches>().AddChangesOf<ToolSwitches>();
        services.AddStore<SettingsFormStore>().AddChangesOf<SettingsFormStore>();
        services.AddStore<Diary>().AddChangesOf<Diary>();
        services.AddStore<QuestionStore>();
        services.AddStore<OptedOutPeople>();
    }

    private static void AddHive(this IServiceCollection services)
    {
        services.AddSingleton<KnownAgents>();
        services.AddSingleton<ToolRegistry>();
        services.AddSingleton<QuestionWriter>();
        services.AddSingleton<HiveGateway>();
        services.AddSingleton<IHive>(MakeRetryingHive);
    }

    private static RetryingHive MakeRetryingHive(IServiceProvider all)
    {
        return new RetryingHive(all.GetRequiredService<HiveGateway>(), all.GetRequiredService<TimeProvider>());
    }

    private static void AddWorkers(this IServiceCollection services)
    {
        services.AddSingleton((IServiceProvider all) => new Lazy<IPlaces>(all.GetRequiredService<IPlaces>));
        services.AddSingleton<WorkerServices>();
        services.AddSingleton<PlaceWorkers>();
        services.AddSingleton<Listener>();
        services.AddSingleton<AnswerReceiver>();
        services.AddSingleton<CommandRegistry>();
    }

    private static void AddCurrentTalk(this IServiceCollection services)
    {
        services.AddScoped<CurrentTalk>();
        services.AddScoped((IServiceProvider all) => all.GetRequiredService<CurrentTalk>().Talk);
        services.AddScoped<AgentClient>();
    }

    private static void AddStandardCommand<TCommand>(this IServiceCollection services) where TCommand : class
    {
        services.AddScoped<TCommand>();
        services.AddSingleton(new CommandSet(typeof(TCommand), true));
    }

    private static void AddSettingsOf(this IServiceCollection services, Type owner)
    {
        IEnumerable<ParameterInfo> wishes = owner.GetConstructors().SelectMany((ConstructorInfo constructor) => constructor.GetParameters());
        IEnumerable<Type> types = wishes.Select((ParameterInfo wish) => wish.ParameterType).Distinct();
        foreach (Type settings in types.Where(SettingMaker.HasSettings))
        {
            services.TryAddSingleton(settings);
            services.AddSingleton(new SettingsSet(settings, null, owner));
        }
    }
}
