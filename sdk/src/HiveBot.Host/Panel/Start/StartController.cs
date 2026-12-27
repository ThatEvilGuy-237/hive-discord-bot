using HiveBot.Host.Entrance;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HiveBot.Host.Panel.Start;

[ApiController]
[Route("api")]
public sealed class StartController(PasswordSignIn signIn, StartCode code) : ControllerBase
{
    public const string TriesPolicy = "tries";

    [HttpGet("start")]
    [AllowAnonymous]
    public StartView Show()
    {
        return new StartView(!signIn.HasPassword, User.Identity is { IsAuthenticated: true });
    }

    [HttpPost("start")]
    [AllowAnonymous]
    [EnableRateLimiting(TriesPolicy)]
    public async Task<IActionResult> Begin(FirstPassword first, CancellationToken stop)
    {
        if (signIn.HasPassword)
        {
            throw new PanelRefusedException("This bot has a password already. Sign in with it.");
        }

        if (!code.Is(first.Code))
        {
            throw new PanelRefusedException("Open the link that the bot printed when it started. It holds a code that only you can see.");
        }

        await SetAsync(first.Password, stop);
        return NoContent();
    }

    [HttpPost("sign-in")]
    [AllowAnonymous]
    [EnableRateLimiting(TriesPolicy)]
    public async Task<IActionResult> SignIn(PasswordBody body)
    {
        if (!signIn.Opens(body.Password))
        {
            throw new PanelRefusedException("That is not the password.");
        }

        await signIn.LetInAsync(HttpContext);
        return NoContent();
    }

    [HttpPost("sign-out")]
    public async Task<IActionResult> Leave()
    {
        await HttpContext.SignOutAsync(PasswordSignIn.Scheme);
        return NoContent();
    }

    [HttpPut("password")]
    [EnableRateLimiting(TriesPolicy)]
    public async Task<IActionResult> Change(ChangedPassword change, CancellationToken stop)
    {
        if (!signIn.Opens(change.Old))
        {
            throw new PanelRefusedException("The old password is not right.");
        }

        await SetAsync(change.New, stop);
        return NoContent();
    }

    private async Task SetAsync(string? password, CancellationToken stop)
    {
        if (!PasswordSignIn.IsGood(password))
        {
            throw new PanelRefusedException($"Take a password of at least {PasswordSignIn.ShortestPassword} characters.");
        }

        await signIn.SetAsync(password!, stop);
        await signIn.LetInAsync(HttpContext);
    }
}
