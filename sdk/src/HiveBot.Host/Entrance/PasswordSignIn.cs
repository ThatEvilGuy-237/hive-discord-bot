using System.Security.Claims;
using System.Security.Cryptography;
using HiveBot.Host.Settings;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace HiveBot.Host.Entrance;

public sealed class PasswordSignIn(BotSettingsStore settings)
{
    public const string Scheme = "panel";
    public const int ShortestPassword = 10;

    private const string Mark = "mark";
    private const int LongestPassword = 200;

    private readonly PasswordHasher<BotSettings> hasher = new PasswordHasher<BotSettings>();

    public bool HasPassword => settings.Now.Password is not null;

    public static bool IsGood(string? password)
    {
        return password?.Length is >= ShortestPassword and <= LongestPassword;
    }

    public bool Opens(string? password)
    {
        return password?.Length <= LongestPassword
            && settings.Now.Password is string known
            && hasher.VerifyHashedPassword(settings.Now, known, password) != PasswordVerificationResult.Failed;
    }

    public Task SetAsync(string password, CancellationToken stop)
    {
        string mark = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(8));
        string hash = hasher.HashPassword(settings.Now, password);
        return settings.ChangeAsync((BotSettings before) => before with { Password = hash, PasswordMark = mark }, stop);
    }

    public Task LetInAsync(HttpContext http)
    {
        ClaimsIdentity identity = new ClaimsIdentity([new Claim(Mark, settings.Now.PasswordMark ?? string.Empty)], Scheme);
        AuthenticationProperties properties = new AuthenticationProperties();
        properties.IsPersistent = true;
        return http.SignInAsync(Scheme, new ClaimsPrincipal(identity), properties);
    }

    public Task CheckAsync(CookieValidatePrincipalContext visit)
    {
        if (visit.Principal?.FindFirstValue(Mark) != settings.Now.PasswordMark)
        {
            visit.RejectPrincipal();
        }

        return Task.CompletedTask;
    }
}
