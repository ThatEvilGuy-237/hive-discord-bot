using HiveBot.DiscordNet;
using HiveBot.DiscordNet.Connection;
using HiveBot.Host;
using HiveBot.Host.Web;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;

namespace HiveBot;

public sealed class HiveBotBuilder
{
    private readonly WebApplicationBuilder builder;
    private readonly HostSettings settings;

    private HiveBotBuilder(string[] args)
    {
        builder = WebApplication.CreateBuilder(args);
        settings = HostSettings.Read(builder.Configuration, builder.Environment.ContentRootPath);
        settings.OpenDataFolder();
        builder.WebHost.UseUrls(settings.Http);
        SetLog(builder.Logging);
        Services.AddBotCore(settings.Data);
        Services.AddDiscord(settings.Data, new DiscordAddress(settings.DiscordApi, settings.DiscordLive));
        Services.AddPanel(settings);
    }

    public IServiceCollection Services => builder.Services;

    public BotWords Words { get; } = new BotWords();

    public BotTiming Timing { get; } = new BotTiming();

    public static HiveBotBuilder Create(string[] args)
    {
        return new HiveBotBuilder(args);
    }

    public HiveBotBuilder AddTools<TTools>(params string[] onlyFor) where TTools : class
    {
        Services.AddTools<TTools>(onlyFor);
        return this;
    }

    public HiveBotBuilder AddCommands<TCommands>() where TCommands : class
    {
        Services.AddCommands<TCommands>();
        return this;
    }

    public HiveBotBuilder AddSettings<TSettings>(string title) where TSettings : class
    {
        Services.AddSettings<TSettings>(title);
        return this;
    }

    public HiveBotApp Build()
    {
        Services.AddSingleton(Words);
        Services.AddSingleton(Timing);
        WebApplication app = builder.Build();
        app.Use(PanelSite.AddHeadersAsync);
        app.UseMiddleware<SameOriginOnly>();
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers().RequireAuthorization();
        app.ServePanel(settings.Panel);
        return new HiveBotApp(app, settings);
    }

    private static void SetLog(ILoggingBuilder log)
    {
        log.AddSimpleConsole((SimpleConsoleFormatterOptions options) => options.SingleLine = true);
        log.AddFilter("Microsoft", LogLevel.Warning);
        log.AddFilter("Microsoft.AspNetCore.DataProtection", LogLevel.Error);
        log.AddFilter("Microsoft.Extensions.Hosting.Internal.Host", LogLevel.Critical);
    }
}
