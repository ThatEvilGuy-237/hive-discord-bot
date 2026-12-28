using HiveBot.DiscordNet.Servers;
using HiveBot.Host.Settings;
using HiveBot.Ids;
using HiveBot.Questions;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Settings;

[ApiController]
[Route("api/settings")]
public sealed class SettingsController(SettingsViewMaker views, BotSettingsStore settings, ServerMap servers) : ControllerBase
{
    [HttpGet]
    public Task<SettingsView> Show(CancellationToken stop)
    {
        return views.ReadAsync(stop);
    }

    [HttpPut("faces")]
    public async Task<SettingsView> UseFaces(FacesBody body, CancellationToken stop)
    {
        await settings.ChangeAsync((BotSettings before) => before with { OwnFaces = body.OwnFaces }, stop);
        return await views.ReadAsync(stop);
    }

    [HttpPut("asking")]
    public async Task<SettingsView> ChangeAsking(AskingBody body, CancellationToken stop)
    {
        await settings.ChangeAsync((BotSettings before) => before with { AsksFirst = body.AsksFirst }, stop);
        return await views.ReadAsync(stop);
    }

    [HttpPut("answers")]
    public async Task<SettingsView> ChangeAnswers(AnswersBody body, CancellationToken stop)
    {
        AnswerRule rule = body.Who == WhoAnswers.OneRole ? RuleForRole(body.Role) : new AnswerRule(body.Who);
        await settings.ChangeAsync((BotSettings before) => before with { Answers = rule }, stop);
        return await views.ReadAsync(stop);
    }

    private AnswerRule RuleForRole(RoleId? id)
    {
        RoleCard? role = id is null ? null : servers.FindRole(id);
        if (role is null)
        {
            throw new PanelRefusedException("Choose the role first.");
        }

        return new AnswerRule(WhoAnswers.OneRole, role.Id, role.Name);
    }
}
