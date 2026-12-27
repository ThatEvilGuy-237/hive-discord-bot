using System.Text.Json;
using System.Text.Json.Serialization;
using HiveBot.Context;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Host.Connections;
using HiveBot.Host.Entrance;
using HiveBot.Host.Live;
using HiveBot.Host.Look;
using HiveBot.Host.Panel.Agents;
using HiveBot.Host.Panel.Channels;
using HiveBot.Host.Panel.Choices;
using HiveBot.Host.Panel.Commands;
using HiveBot.Host.Panel.Home;
using HiveBot.Host.Panel.Practice;
using HiveBot.Host.Panel.Settings;
using HiveBot.Host.Practice;
using HiveBot.Host.Settings;
using HiveBot.Host.Web;
using HttpJsonOptions = Microsoft.AspNetCore.Http.Json.JsonOptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace HiveBot.Host;

internal static class PanelServices
{
    public static void AddPanel(this IServiceCollection services, HostSettings settings)
    {
        services.AddSingleton(settings);
        services.AddStore<BotSettingsStore>();
        services.AddEntrance(settings.Data);
        services.AddConnections();
        services.AddPractice();
        services.AddLook();
        services.AddPages();
        services.AddAddresses();
    }

    internal static void SetJson(JsonSerializerOptions options)
    {
        options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.KebabCaseLower, false));
    }

    private static void AddConnections(this IServiceCollection services)
    {
        services.AddSingleton<LiveUpdates>();
        services.AddSingleton<HiveConnection>();
        services.AddSingleton<DiscordConnection>();
        services.AddSingleton<PickFinder>();
        services.AddHostedService<BotWorker>();
    }

    private static void AddPractice(this IServiceCollection services)
    {
        services.AddSingleton<PracticeRoom>();
        services.AddSingleton<PracticeCommands>();
        services.AddSingleton<PracticeSession>();
        services.AddSingleton<PracticeAnswers>();
        services.AddSingleton<IPlaces, AllPlaces>();
    }

    private static void AddLook(this IServiceCollection services)
    {
        services.AddStore<LookStore>();
        services.AddStore<AppIconStore>();
        services.AddSingleton<LookPainter>();
    }

    private static void AddPages(this IServiceCollection services)
    {
        services.AddSingleton<IAgentPictures, AgentPictures>();
        services.AddSingleton<AgentCardMaker>();
        services.AddSingleton<AvailableChoicesReader>();
        services.AddSingleton<ChannelViewMaker>();
        services.AddSingleton<CommandCardMaker>();
        services.AddSingleton<CommandEditor>();
        services.AddSingleton<DiaryPages>();
        services.AddSingleton<DiscordViewMaker>();
        services.AddSingleton<SettingsViewMaker>();
    }

    private static void AddAddresses(this IServiceCollection services)
    {
        services.ConfigureHttpJsonOptions((HttpJsonOptions options) => SetJson(options.SerializerOptions));
        IMvcBuilder controllers = services.AddControllers((MvcOptions options) => options.Filters.Add<TroubleFilter>());
        controllers.AddApplicationPart(typeof(PanelServices).Assembly);
        controllers.AddJsonOptions((JsonOptions options) => SetJson(options.JsonSerializerOptions));
    }
}
