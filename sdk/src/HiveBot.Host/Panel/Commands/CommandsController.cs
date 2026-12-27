using HiveBot.Commands;
using HiveBot.Host.Panel.Choices;
using HiveBot.Tools;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Commands;

[ApiController]
[Route("api")]
public sealed class CommandsController(CommandCardMaker cards, CommandEditor editor, AvailableChoicesReader available) : ControllerBase
{
    [HttpGet("commands")]
    public async Task<CommandsView> List(CancellationToken stop)
    {
        AvailableChoices choices = await available.ReadAsync(stop);
        return new CommandsView(cards.ReadCommands(), cards.ReadTools(), choices.Servers, choices.Agents);
    }

    [HttpPut("commands/{name}")]
    public async Task<CommandCard> SaveCommand(string name, CommandBody body, CancellationToken stop)
    {
        CommandInfo command = await editor.SaveCommandAsync(name, body, stop);
        return cards.Describe(command);
    }

    [HttpPut("tools/{name}")]
    public async Task<ToolCard> SaveTool(string name, ToolBody body, CancellationToken stop)
    {
        ToolInfo tool = await editor.SaveToolAsync(name, body, stop);
        return cards.Describe(tool);
    }
}
