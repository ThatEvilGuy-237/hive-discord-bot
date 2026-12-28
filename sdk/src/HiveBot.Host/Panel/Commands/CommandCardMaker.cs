using HiveBot.Commands;
using HiveBot.Host.Panel.Fields;
using HiveBot.Settings;
using HiveBot.Tools;

namespace HiveBot.Host.Panel.Commands;

public sealed class CommandCardMaker(
    CommandRegistry commands,
    CommandRuleStore rules,
    ToolRegistry tools,
    ToolSwitches switches,
    SettingsFormStore settings)
{
    public IReadOnlyList<CommandCard> ReadCommands()
    {
        return [.. commands.All.OrderBy((CommandInfo command) => command.IsAlwaysThere).Select(Describe)];
    }

    public IReadOnlyList<ToolCard> ReadTools()
    {
        return [.. tools.All.Select(Describe)];
    }

    public CommandCard Describe(CommandInfo command)
    {
        CommandRule rule = rules.Of(command);
        PickCard? role = rule.Role is null ? null : PickCard.Of(rule.Role);
        IReadOnlyList<PickCard> places = [.. rule.OnlyIn.Select(PickCard.Of)];
        CommandCard card = new CommandCard(
            command.Name,
            command.About,
            rule.IsOn,
            command.IsAlwaysThere,
            command.IsOnlyForYou,
            rule.Who,
            role,
            places);
        return card with { Options = [.. command.Options.Select(OptionCard.Of)], Settings = FieldView.AllOf(settings.Of(command.Type)) };
    }

    public ToolCard Describe(ToolInfo tool)
    {
        IReadOnlyList<FieldView> fields = FieldView.AllOf(settings.Of(tool.Set.Type));
        bool asksFirst = tools.AsksFirst && !tool.ReadsOnly;
        return new ToolCard(tool.Name, tool.About, switches.IsOn(tool), tool.ReadsOnly, asksFirst, tool.Set.OnlyFor, fields);
    }
}
