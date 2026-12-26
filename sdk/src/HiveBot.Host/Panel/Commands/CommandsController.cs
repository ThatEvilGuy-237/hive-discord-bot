using System.Text.Json;
using HiveBot.Commands;
using HiveBot.DiscordNet.Servers;
using HiveBot.Host.Connections;
using HiveBot.Host.Panel.Agents;
using HiveBot.Settings;
using HiveBot.Tools;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Commands;

[ApiController]
[Route("api")]
public sealed class CommandsController(
    CommandCards cards, CommandBook commands, CommandRuleBook rules, ToolKit tools, ToolSwitches switches, OwnSettingsBook settings, Picks picks, ServerMap servers, AgentCards agents,
    BotConnections connections) : ControllerBase
{
    [HttpGet("commands")]
    public async Task<CommandsView> List(CancellationToken stop)
    {
        await connections.TryReadingAgentsAsync(stop);
        return new CommandsView(cards.ReadCommands(), cards.ReadTools(), servers.Read(), agents.Read());
    }

    [HttpPut("commands/{name}")]
    public async Task<CommandCard> SaveCommand(string name, CommandBody body, CancellationToken stop)
    {
        OwnCommand command = commands.Find(name) ?? throw new PanelRefusedException($"There is no command /{name}.");
        if (command.IsAlwaysThere)
        {
            throw new PanelRefusedException($"/{name} is always there, for everybody.");
        }

        CommandRule before = rules.Of(command);
        CommandRule rule = new CommandRule(name) with { IsOn = body.IsOn, Who = body.Who, Role = RoleOf(body, before), OnlyIn = PlacesOf(body, before) };
        await SaveSettingsAsync(settings.Of(command.Type), body.Settings, stop);
        await rules.SaveAsync(rule, stop);
        return cards.Describe(command);
    }

    [HttpPut("tools/{name}")]
    public async Task<ToolCard> SaveTool(string name, ToolBody body, CancellationToken stop)
    {
        OwnTool tool = tools.All.FirstOrDefault((OwnTool one) => one.Name == name) ?? throw new PanelRefusedException($"There is no tool called \"{name}\".");
        await SaveSettingsAsync(settings.Of(tool.Box.Type), body.Settings, stop);
        await switches.TurnAsync(tool, body.IsOn, stop);
        return cards.Describe(tool);
    }

    private async Task SaveSettingsAsync(OwnSettings? own, IReadOnlyDictionary<string, JsonElement>? given, CancellationToken stop)
    {
        if (own is not null && given is { Count: > 0 })
        {
            await settings.SaveAsync(own, own.Check(given, picks), stop);
        }
    }

    private Role? RoleOf(CommandBody body, CommandRule before)
    {
        if (body.Who != WhoMayUse.OneRole)
        {
            return null;
        }

        return picks.FindRole(body.Role ?? string.Empty) ?? (before.Role?.Id == body.Role ? before.Role : null) ?? throw new PanelRefusedException("Choose the role first.");
    }

    private IReadOnlyList<Place> PlacesOf(CommandBody body, CommandRule before)
    {
        return [.. (body.OnlyIn ?? []).Select((string id) => picks.FindPlace(id) ?? before.OnlyIn.FirstOrDefault((Place one) => one.Id == id)
            ?? throw new PanelRefusedException("The bot does not see one of these channels any more. Take it out."))];
    }
}
