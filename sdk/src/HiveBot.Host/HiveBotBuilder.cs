using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using HiveBot.DiscordNet;
using HiveBot.DiscordNet.Lines;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Host;
using HiveBot.Host.Connections;
using HiveBot.Host.Entrance;
using HiveBot.Host.Live;
using HiveBot.Host.Look;
using HiveBot.Host.Panel.Agents;
using HiveBot.Host.Panel.Channels;
using HiveBot.Host.Panel.Commands;
using HiveBot.Host.Panel.Start;
using HiveBot.Host.Practice;
using HiveBot.Host.Settings;
using HiveBot.Host.Web;
using HiveBot.Settings;
using HiveBot.Talking;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;

namespace HiveBot;

public sealed class HiveBotBuilder
{
    private const string Cookie = "hive-bot";
    private const int TriesAMinute = 10;

    private readonly WebApplicationBuilder builder;
    private readonly HostSettings settings;

    private HiveBotBuilder(string[] args)
    {
        builder = WebApplication.CreateBuilder(args);
        settings = HostSettings.Read(builder.Configuration, builder.Environment.ContentRootPath);
        settings.OpenDataFolder();
        builder.WebHost.UseUrls(settings.Http);
        builder.Logging.AddSimpleConsole((SimpleConsoleFormatterOptions options) => options.SingleLine = true);
        builder.Logging.AddFilter("Microsoft", LogLevel.Warning);
        builder.Logging.AddFilter("Microsoft.AspNetCore.DataProtection", LogLevel.Error);
        builder.Logging.AddFilter("Microsoft.Extensions.Hosting.Internal.Host", LogLevel.Critical);
        Services.AddBotCore(settings.Data);
        Services.AddDiscord(settings.Data, new WhereDiscordIs(settings.DiscordApi, settings.DiscordLive));
        AddPanel();
    }

    public IServiceCollection Services => builder.Services;

    public BotWords Words { get; } = new BotWords();

    public Manners Manners { get; } = new Manners();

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
        Services.AddSingleton(Manners);
        WebApplication app = builder.Build();
        app.Use(PanelSite.AddHeadersAsync);
        app.UseMiddleware<OwnPagesOnly>();
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers().RequireAuthorization();
        app.ServePanel(settings.Panel);
        return new HiveBotApp(app, settings);
    }

    private void AddPanel()
    {
        BotShelf shelf = new BotShelf(settings.Data);
        Services.AddSingleton(new SettingsBook(shelf));
        Services.AddSingleton(new LookBook(shelf, new PictureBook(Path.Combine(settings.Data, "app-icons"))));
        Services.AddDataProtection().SetApplicationName(Cookie).PersistKeysToFileSystem(Directory.CreateDirectory(Path.Combine(settings.Data, "keys")));
        Services.AddSingleton<SecretBox>();
        Services.AddSingleton<ISeal>((IServiceProvider all) => all.GetRequiredService<SecretBox>());
        Services.AddSingleton<PasswordDoor>();
        Services.AddSingleton<StartCode>();
        Services.AddSingleton<LiveLine>();
        Services.AddSingleton<PracticeRoom>();
        Services.AddSingleton<PracticeStage>();
        Services.AddSingleton<IPlaces, AllPlaces>();
        Services.AddSingleton<AgentCards>();
        Services.AddSingleton<IAgentPictures, AgentPictures>();
        Services.AddSingleton<ChannelViews>();
        Services.AddSingleton<CommandCards>();
        Services.AddSingleton<Picks>();
        Services.AddSingleton(settings);
        Services.AddSingleton<BotConnections>();
        Services.AddHostedService<BotWorker>();
        Services.AddAuthorization();
        Services.AddAuthentication(PasswordDoor.Scheme).AddCookie(PasswordDoor.Scheme, SetCookie);
        Services.AddRateLimiter(SetKnocking);
        Services.AddControllers((MvcOptions options) => options.Filters.Add<TroubleFilter>())
            .AddApplicationPart(typeof(HiveBotBuilder).Assembly)
            .AddJsonOptions((JsonOptions options) => SetJson(options.JsonSerializerOptions));
        Services.ConfigureHttpJsonOptions((Microsoft.AspNetCore.Http.Json.JsonOptions options) => SetJson(options.SerializerOptions));
    }

    internal static void SetJson(JsonSerializerOptions options)
    {
        options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.KebabCaseLower, false));
    }

    private static void SetKnocking(RateLimiterOptions options)
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        options.AddFixedWindowLimiter(StartController.Knocking, (FixedWindowRateLimiterOptions door) =>
        {
            door.PermitLimit = TriesAMinute;
            door.Window = TimeSpan.FromMinutes(1);
            door.QueueLimit = 0;
        });
        options.OnRejected = async (OnRejectedContext context, CancellationToken stop) =>
            await context.HttpContext.Response.WriteAsJsonAsync(new Host.Panel.ProblemCard("Too many tries. Wait a minute."), stop);
    }

    private void SetCookie(CookieAuthenticationOptions options)
    {
        options.Cookie.Name = Cookie;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        options.SlidingExpiration = true;
        options.Events.OnValidatePrincipal = (CookieValidatePrincipalContext visit) => visit.HttpContext.RequestServices.GetRequiredService<PasswordDoor>().CheckAsync(visit);
        options.Events.OnRedirectToLogin = (RedirectContext<CookieAuthenticationOptions> redirect) =>
        {
            redirect.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
    }
}
