using HiveBot.DiscordNet.Servers;
using HiveBot.Host.Connections;
using HiveBot.Host.Web;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Settings;

[ApiController]
[Route("api/settings")]
public sealed class DiscordSettingsController(SettingsViewMaker views, DiscordConnection discord, BotProfile profile) : ControllerBase
{
    private const int BiggestPicture = 8_000_000;
    private const int ShortestName = 2;

    [HttpPut("discord")]
    public async Task<SettingsView> Use(TokenBody body, CancellationToken stop)
    {
        await discord.ConnectAsync(body.Token, stop);
        return await views.ReadAsync(stop);
    }

    [HttpPost("discord/again")]
    public async Task<SettingsView> ConnectAgain(CancellationToken stop)
    {
        await discord.ConnectAgainAsync(stop);
        return await views.ReadAsync(stop);
    }

    [HttpDelete("discord")]
    public async Task<SettingsView> Leave(CancellationToken stop)
    {
        await discord.DisconnectAsync(stop);
        return await views.ReadAsync(stop);
    }

    [HttpPut("name")]
    public async Task<SettingsView> ChangeName(NameBody body, CancellationToken stop)
    {
        string name = (body.Name ?? string.Empty).Trim();
        if (name.Length is < ShortestName or > DiscordLimits.BotName)
        {
            throw new PanelRefusedException($"A name on Discord has {ShortestName} to {DiscordLimits.BotName} characters.");
        }

        await profile.ChangeNameAsync(name);
        discord.AskAgainSoon();
        return await views.ReadAsync(stop);
    }

    [HttpPut("picture")]
    [RequestSizeLimit(BiggestPicture)]
    public async Task<SettingsView> ChangePicture(CancellationToken stop)
    {
        byte[] picture = await Request.ReadBytesAsync(stop);
        await profile.ChangePictureAsync(picture);
        discord.AskAgainSoon();
        return await views.ReadAsync(stop);
    }
}
