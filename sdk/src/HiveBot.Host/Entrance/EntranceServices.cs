using System.Threading.RateLimiting;
using HiveBot.Host.Panel;
using HiveBot.Host.Panel.Start;
using HiveBot.Host.Settings;
using HiveBot.Settings;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.DependencyInjection;

namespace HiveBot.Host.Entrance;

internal static class EntranceServices
{
    private const string Cookie = "hive-bot";
    private const string KeysFolder = "keys";
    private const int TriesAMinute = 10;

    private static readonly TimeSpan StaysSignedIn = TimeSpan.FromDays(30);

    public static void AddEntrance(this IServiceCollection services, string folder)
    {
        DirectoryInfo keys = Directory.CreateDirectory(Path.Combine(folder, KeysFolder));
        services.AddDataProtection().SetApplicationName(Cookie).PersistKeysToFileSystem(keys);
        services.AddSingleton<SecretProtector>();
        services.AddSingleton<ISecretProtector>((IServiceProvider all) => all.GetRequiredService<SecretProtector>());
        services.AddSingleton<PasswordSignIn>();
        services.AddSingleton<StartCode>();
        services.AddAuthorization();
        services.AddAuthentication(PasswordSignIn.Scheme).AddCookie(PasswordSignIn.Scheme, SetCookie);
        services.AddRateLimiter(SetTries);
    }

    private static void SetCookie(CookieAuthenticationOptions options)
    {
        options.Cookie.Name = Cookie;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = StaysSignedIn;
        options.SlidingExpiration = true;
        options.Events.OnValidatePrincipal = CheckPasswordAsync;
        options.Events.OnRedirectToLogin = AnswerNotSignedIn;
    }

    private static Task CheckPasswordAsync(CookieValidatePrincipalContext visit)
    {
        PasswordSignIn signIn = visit.HttpContext.RequestServices.GetRequiredService<PasswordSignIn>();
        return signIn.CheckAsync(visit);
    }

    private static Task AnswerNotSignedIn(RedirectContext<CookieAuthenticationOptions> redirect)
    {
        redirect.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    }

    private static void SetTries(RateLimiterOptions options)
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        options.AddFixedWindowLimiter(StartController.TriesPolicy, SetTriesAMinute);
        options.OnRejected = AnswerTooManyTriesAsync;
    }

    private static void SetTriesAMinute(FixedWindowRateLimiterOptions window)
    {
        window.PermitLimit = TriesAMinute;
        window.Window = TimeSpan.FromMinutes(1);
        window.QueueLimit = 0;
    }

    private static async ValueTask AnswerTooManyTriesAsync(OnRejectedContext context, CancellationToken stop)
    {
        ProblemCard problem = new ProblemCard("Too many tries. Wait a minute.");
        await context.HttpContext.Response.WriteAsJsonAsync(problem, stop);
    }
}
