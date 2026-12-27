using System.Text.Json;
using HiveBot.Commands;
using HiveBot.Host.Connections;
using HiveBot.Settings;
using HiveBot.Tools;

namespace HiveBot.Host.Panel.Commands;

public sealed class CommandEditor(
    CommandBook commands,
    CommandRuleStore rules,
    ToolKit tools,
    ToolSwitches switches,
    SettingsFormStore settings,
    Picks picks)
{
    public async Task<OwnCommand> SaveCommandAsync(string name, CommandBody body, CancellationToken stop)
    {
        OwnCommand command = commands.Find(name) ?? throw new PanelRefusedException($"There is no command /{name}.");
        if (command.IsAlwaysThere)
        {
            throw new PanelRefusedException($"/{name} is always there, for everybody.");
        }

        CommandRule before = rules.Of(command);
        CommandRule rule = before with { IsOn = body.IsOn, Who = body.Who, Role = ChooseRole(body, before), OnlyIn = ChoosePlaces(body, before) };
        await SaveSettingsAsync(command.Type, body.Settings, stop);
        await rules.SaveAsync(rule, stop);
        return command;
    }

    public async Task<OwnTool> SaveToolAsync(string name, ToolBody body, CancellationToken stop)
    {
        OwnTool tool = tools.Find(name) ?? throw new PanelRefusedException($"There is no tool called \"{name}\".");
        await SaveSettingsAsync(tool.Box.Type, body.Settings, stop);
        await switches.TurnAsync(tool, body.IsOn, stop);
        return tool;
    }

    private async Task SaveSettingsAsync(Type owner, IReadOnlyDictionary<string, JsonElement>? given, CancellationToken stop)
    {
        OwnSettings? own = settings.Of(owner);
        if (own is null || given is null || given.Count == 0)
        {
            return;
        }

        IReadOnlyDictionary<string, JsonElement> right = own.Check(given, picks);
        await settings.SaveAsync(own, right, stop);
    }

    private Role? ChooseRole(CommandBody body, CommandRule before)
    {
        if (body.Who != WhoMayUse.OneRole)
        {
            return null;
        }

        Role? role = picks.FindRole(body.Role ?? string.Empty);
        if (role is not null)
        {
            return role;
        }

        bool isTheOldOne = before.Role is not null && before.Role.Id == body.Role;
        return isTheOldOne ? before.Role : throw new PanelRefusedException("Choose the role first.");
    }

    private IReadOnlyList<Place> ChoosePlaces(CommandBody body, CommandRule before)
    {
        IEnumerable<string> ids = body.OnlyIn ?? [];
        return [.. ids.Select((string id) => ChoosePlace(id, before))];
    }

    private Place ChoosePlace(string id, CommandRule before)
    {
        Place? place = picks.FindPlace(id) ?? before.OnlyIn.FirstOrDefault((Place old) => old.Id == id);
        return place ?? throw new PanelRefusedException("The bot does not see one of these channels any more. Take it out.");
    }
}
