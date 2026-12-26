using HiveBot.DiscordNet.Lines;
using HiveBot.DiscordNet.Rooms;
using HiveBot.DiscordNet.Servers;
using HiveBot.Host.Connections;
using HiveBot.Host.Settings;
using HiveBot.Questions;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Settings;

[ApiController]
[Route("api/settings")]
public sealed class SettingsController(
    SettingsBook book, BotConnections connections, DiscordLine discord, ServerMap servers, BotProfile profile, OwnFaces faces, QuestionDesk questions) : ControllerBase
{
    private const int BiggestPicture = 8_000_000;
    private const int LongestName = 32;

    [HttpGet]
    public async Task<SettingsView> Show(CancellationToken stop)
    {
        BotCard? bot = await connections.ReadBotAsync(stop);
        IReadOnlyList<RoleChoice> roles = [.. servers.Read().SelectMany((ServerCard server) => server.Roles.Select((RoleCard role) => new RoleChoice(role.Id, role.Name, server.Name)))];
        BotSettings now = book.Now;
        string? address = now.HiveAddress is null ? null : new Uri(now.HiveAddress).GetLeftPart(UriPartial.Authority);
        return new SettingsView(now.DiscordToken is not null, bot, discord.State, connections.Hive, address, now.OwnFaces, now.Answers, roles);
    }

    [HttpPut("discord")]
    public async Task<SettingsView> UseDiscord(TokenBody body, CancellationToken stop)
    {
        await connections.UseDiscordAsync(body.Token, stop);
        return await Show(stop);
    }

    [HttpPost("discord/again")]
    public async Task<SettingsView> ConnectAgain(CancellationToken stop)
    {
        await connections.ConnectAgainAsync(stop);
        return await Show(stop);
    }

    [HttpDelete("discord")]
    public async Task<SettingsView> LeaveDiscord(CancellationToken stop)
    {
        await connections.LeaveDiscordAsync(stop);
        return await Show(stop);
    }

    [HttpPut("hive")]
    public async Task<SettingsView> UseHive(HiveBody body, CancellationToken stop)
    {
        await connections.UseHiveAsync(body.Address, body.Key, stop);
        return await Show(stop);
    }

    [HttpDelete("hive")]
    public async Task<SettingsView> LeaveHive(CancellationToken stop)
    {
        await connections.LeaveHiveAsync(stop);
        return await Show(stop);
    }

    [HttpPut("faces")]
    public async Task<SettingsView> UseFaces(FacesBody body, CancellationToken stop)
    {
        await book.ChangeAsync((BotSettings before) => before with { OwnFaces = body.OwnFaces }, stop);
        faces.AreOn = body.OwnFaces;
        return await Show(stop);
    }

    [HttpPut("answers")]
    public async Task<SettingsView> ChangeAnswers(AnswersBody body, CancellationToken stop)
    {
        RoleCard? role = servers.Read().SelectMany((ServerCard server) => server.Roles).FirstOrDefault((RoleCard one) => one.Id == body.Role);
        if (body.Who == WhoAnswers.OneRole && role is null)
        {
            throw new PanelRefusedException("Choose the role first.");
        }

        AnswerRule rule = body.Who == WhoAnswers.OneRole ? new AnswerRule(body.Who, role!.Id, role.Name) : new AnswerRule(body.Who);
        await book.ChangeAsync((BotSettings before) => before with { Answers = rule }, stop);
        questions.Rule = rule;
        return await Show(stop);
    }

    [HttpPut("name")]
    public async Task<SettingsView> ChangeName(NameBody body, CancellationToken stop)
    {
        string name = (body.Name ?? string.Empty).Trim();
        if (name.Length is < 2 or > LongestName)
        {
            throw new PanelRefusedException($"A name on Discord has 2 to {LongestName} characters.");
        }

        await profile.ChangeNameAsync(name);
        connections.AskAgainSoon();
        return await Show(stop);
    }

    [HttpPut("picture")]
    [RequestSizeLimit(BiggestPicture)]
    public async Task<SettingsView> ChangePicture(CancellationToken stop)
    {
        using MemoryStream picture = new MemoryStream();
        await Request.Body.CopyToAsync(picture, stop);
        await profile.ChangePictureAsync(picture.ToArray());
        connections.AskAgainSoon();
        return await Show(stop);
    }
}
