using HiveBot.Host.Entrance;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HiveBot.Host.Panel.Start;

[ApiController]
[Route("api")]
public sealed class StartController(PasswordDoor door, StartCode code) : ControllerBase
{
    public const string Knocking = "knocking";

    [HttpGet("start")]
    [AllowAnonymous]
    public StartView Show()
    {
        return new StartView(!door.HasPassword, User.Identity is { IsAuthenticated: true });
    }

    [HttpPost("start")]
    [AllowAnonymous]
    [EnableRateLimiting(Knocking)]
    public async Task<IActionResult> Begin(FirstPassword first, CancellationToken stop)
    {
        if (door.HasPassword)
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
    [EnableRateLimiting(Knocking)]
    public async Task<IActionResult> SignIn(PasswordBody body)
    {
        if (!door.Opens(body.Password))
        {
            throw new PanelRefusedException("That is not the password.");
        }

        await door.LetInAsync(HttpContext);
        return NoContent();
    }

    [HttpPost("sign-out")]
    public async Task<IActionResult> Leave()
    {
        await HttpContext.SignOutAsync(PasswordDoor.Scheme);
        return NoContent();
    }

    [HttpPut("password")]
    [EnableRateLimiting(Knocking)]
    public async Task<IActionResult> Change(ChangedPassword change, CancellationToken stop)
    {
        if (!door.Opens(change.Old))
        {
            throw new PanelRefusedException("The old password is not right.");
        }

        await SetAsync(change.New, stop);
        return NoContent();
    }

    private async Task SetAsync(string? password, CancellationToken stop)
    {
        if (!PasswordDoor.IsGood(password))
        {
            throw new PanelRefusedException($"Take a password of at least {PasswordDoor.ShortestPassword} characters.");
        }

        await door.SetAsync(password!, stop);
        await door.LetInAsync(HttpContext);
    }
}
