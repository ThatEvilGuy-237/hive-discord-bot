using System.Reflection;
using HiveBot.Channels;
using HiveBot.Commands;
using HiveBot.Commands.Standard;
using HiveBot.Diaries;
using HiveBot.Hive;
using HiveBot.Listening;
using HiveBot.Questions;
using HiveBot.Settings;
using HiveBot.Speaking;
using HiveBot.Talking;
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
        services.AddSingleton(new EngineShelf(folder));
        services.AddSingleton(new BotShelf(Path.Combine(folder, OwnFolder)));
        services.AddBooks();
        services.AddHive();
        services.AddDesks();
        services.AddCurrentTalk();
        services.AddSettings<Manners>("How patient it is");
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
        return services.AddSingleton(new ToolBox(typeof(TTools), onlyFor));
    }

    public static IServiceCollection AddSettings<TSettings>(this IServiceCollection services, string title) where TSettings : class
    {
        services.TryAddSingleton<TSettings>();
        return services.AddSingleton(new SettingsSet(typeof(TSettings), title));
    }

    public static IServiceCollection AddBook<TBook>(this IServiceCollection services) where TBook : class, IBook
    {
        services.AddSingleton<TBook>();
        return services.AddSingleton<IBook>((IServiceProvider all) => all.GetRequiredService<TBook>());
    }

    public static IServiceCollection AddChangesOf<TSource>(this IServiceCollection services) where TSource : class, IChanges
    {
        return services.AddSingleton<IChanges>((IServiceProvider all) => all.GetRequiredService<TSource>());
    }

    public static async Task OpenBooksAsync(this IServiceProvider all, CancellationToken stop)
    {
        foreach (IBook book in all.GetServices<IBook>())
        {
            await book.OpenAsync(stop);
        }
    }

    private static void AddBooks(this IServiceCollection services)
    {
        services.AddBook<ChannelBook>().AddChangesOf<ChannelBook>();
        services.AddBook<CommandRuleBook>().AddChangesOf<CommandRuleBook>();
        services.AddBook<ToolSwitches>().AddChangesOf<ToolSwitches>();
        services.AddBook<OwnSettingsBook>().AddChangesOf<OwnSettingsBook>();
        services.AddBook<Diary>().AddChangesOf<Diary>();
        services.AddBook<QuestionBook>();
        services.AddBook<LeftOutBook>();
    }

    private static void AddHive(this IServiceCollection services)
    {
        services.AddSingleton<KnownAgents>();
        services.AddSingleton<ToolKit>();
        services.AddSingleton<QuestionWriter>();
        services.AddSingleton<HiveLine>();
        services.AddSingleton<IHive>(MakePatientHive);
    }

    private static PatientHive MakePatientHive(IServiceProvider all)
    {
        return new PatientHive(all.GetRequiredService<HiveLine>(), all.GetRequiredService<TimeProvider>());
    }

    private static void AddDesks(this IServiceCollection services)
    {
        services.AddSingleton((IServiceProvider all) => new Lazy<IPlaces>(all.GetRequiredService<IPlaces>));
        services.AddSingleton<DeskHelp>();
        services.AddSingleton<DeskRoom>();
        services.AddSingleton<Listener>();
        services.AddSingleton<QuestionDesk>();
        services.AddSingleton<CommandBook>();
    }

    private static void AddCurrentTalk(this IServiceCollection services)
    {
        services.AddScoped<CurrentTalk>();
        services.AddScoped((IServiceProvider all) => all.GetRequiredService<CurrentTalk>().Talk);
        services.AddScoped<AgentDoor>();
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
