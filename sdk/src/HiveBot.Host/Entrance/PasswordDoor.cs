using System.Security.Claims;
using System.Security.Cryptography;
using HiveBot.Host.Settings;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace HiveBot.Host.Entrance;

public sealed class PasswordDoor(SettingsBook book)
{
    public const string Scheme = "panel";
    public const int ShortestPassword = 10;

    private const string Mark = "mark";
    private const int LongestPassword = 200;

    private readonly PasswordHasher<BotSettings> hasher = new PasswordHasher<BotSettings>();

    public bool HasPassword => book.Now.Password is not null;

    public static bool IsGood(string? password)
    {
        return password?.Length is >= ShortestPassword and <= LongestPassword;
    }

    public bool Opens(string? password)
    {
        return password?.Length <= LongestPassword
            && book.Now.Password is string known
            && hasher.VerifyHashedPassword(book.Now, known, password) != PasswordVerificationResult.Failed;
    }

    public Task SetAsync(string password, CancellationToken stop)
    {
        string mark = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(8));
        return book.ChangeAsync((BotSettings before) => before with { Password = hasher.HashPassword(before, password), PasswordMark = mark }, stop);
    }

    public Task LetInAsync(HttpContext http)
    {
        ClaimsIdentity identity = new ClaimsIdentity([new Claim(Mark, book.Now.PasswordMark ?? string.Empty)], Scheme);
        AuthenticationProperties properties = new AuthenticationProperties();
        properties.IsPersistent = true;
        return http.SignInAsync(Scheme, new ClaimsPrincipal(identity), properties);
    }

    public Task CheckAsync(CookieValidatePrincipalContext visit)
    {
        if (visit.Principal?.FindFirstValue(Mark) != book.Now.PasswordMark)
        {
            visit.RejectPrincipal();
        }

        return Task.CompletedTask;
    }
}
