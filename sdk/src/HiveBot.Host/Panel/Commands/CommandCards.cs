using HiveBot.Commands;
using HiveBot.Host.Panel.Fields;
using HiveBot.Settings;
using HiveBot.Tools;

namespace HiveBot.Host.Panel.Commands;

public sealed class CommandCards(CommandBook commands, CommandRuleBook rules, ToolKit tools, ToolSwitches switches, OwnSettingsBook settings)
{
    public IReadOnlyList<CommandCard> ReadCommands()
    {
        return [.. commands.All.OrderBy((OwnCommand one) => one.IsAlwaysThere).Select(Describe)];
    }

    public IReadOnlyList<ToolCard> ReadTools()
    {
        return [.. tools.All.Select(Describe)];
    }

    public CommandCard Describe(OwnCommand command)
    {
        CommandRule rule = rules.Of(command);
        PickCard? role = rule.Role is null ? null : new PickCard(rule.Role.Id, rule.Role.Name);
        IReadOnlyList<PickCard> places = [.. rule.OnlyIn.Select((Place one) => new PickCard(one.Id, one.Name))];
        IReadOnlyList<OptionCard> options = [.. command.Options.Select((OwnOption one) => new OptionCard(one.Name, one.About, one.Kind, one.IsNeeded, one.Usual, one.Choices))];
        CommandCard card = new CommandCard(command.Name, command.About, rule.IsOn, command.IsAlwaysThere, command.IsOnlyForYou, rule.Who, role, places);
        return card with { Options = options, Settings = FieldView.AllOf(settings.Of(command.Type)) };
    }

    public ToolCard Describe(OwnTool tool)
    {
        return new ToolCard(tool.Name, tool.About, switches.IsOn(tool), tool.ReadsOnly, tool.Box.OnlyFor, FieldView.AllOf(settings.Of(tool.Box.Type)));
    }
}
