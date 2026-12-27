using System.Text.Json;
using HiveBot.Commands;
using HiveBot.Host.Connections;
using HiveBot.Ids;
using HiveBot.Settings;
using HiveBot.Tools;

namespace HiveBot.Host.Panel.Commands;

public sealed class CommandEditor(
    CommandRegistry commands,
    CommandRuleStore rules,
    ToolRegistry tools,
    ToolSwitches switches,
    SettingsFormStore settings,
    PickFinder picks)
{
    public async Task<CommandInfo> SaveCommandAsync(string name, CommandBody body, CancellationToken stop)
    {
        CommandInfo command = commands.Find(name) ?? throw new PanelRefusedException($"There is no command /{name}.");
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

    public async Task<ToolInfo> SaveToolAsync(string name, ToolBody body, CancellationToken stop)
    {
        ToolInfo tool = tools.Find(name) ?? throw new PanelRefusedException($"There is no tool called \"{name}\".");
        await SaveSettingsAsync(tool.Set.Type, body.Settings, stop);
        await switches.TurnAsync(tool, body.IsOn, stop);
        return tool;
    }

    private async Task SaveSettingsAsync(Type owner, IReadOnlyDictionary<string, JsonElement>? given, CancellationToken stop)
    {
        SettingsForm? form = settings.Of(owner);
        if (form is null || given is null || given.Count == 0)
        {
            return;
        }

        IReadOnlyDictionary<string, JsonElement> right = form.Check(given, picks);
        await settings.SaveAsync(form, right, stop);
    }

    private Role? ChooseRole(CommandBody body, CommandRule before)
    {
        if (body.Who != WhoMayUse.OneRole)
        {
            return null;
        }

        Role? role = body.Role is null ? null : picks.FindRole(body.Role);
        if (role is not null)
        {
            return role;
        }

        bool isTheOldOne = before.Role is not null && before.Role.Id == body.Role;
        return isTheOldOne ? before.Role : throw new PanelRefusedException("Choose the role first.");
    }

    private IReadOnlyList<Place> ChoosePlaces(CommandBody body, CommandRule before)
    {
        IEnumerable<PlaceId> ids = body.OnlyIn ?? [];
        return [.. ids.Select((PlaceId id) => ChoosePlace(id, before))];
    }

    private Place ChoosePlace(PlaceId id, CommandRule before)
    {
        Place? place = picks.FindPlace(id) ?? before.OnlyIn.FirstOrDefault((Place old) => old.Id == id);
        return place ?? throw new PanelRefusedException("The bot does not see one of these channels any more. Take it out.");
    }
}
