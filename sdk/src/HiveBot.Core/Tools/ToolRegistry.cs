using HiveBot.Context;
using HiveBot.Ids;
using HiveBot.Texts;
using Microsoft.Extensions.DependencyInjection;

namespace HiveBot.Tools;

public sealed class ToolRegistry
{
    private readonly IServiceScopeFactory scopes;
    private readonly ToolSwitches switches;

    public ToolRegistry(IServiceScopeFactory scopes, IEnumerable<ToolSet> sets, ToolSwitches switches)
    {
        this.scopes = scopes;
        this.switches = switches;
        All = [.. sets.SelectMany(ToolInfo.ReadAll)];
        string? twice = SameName.FindIn(All.Select((ToolInfo tool) => tool.Name));
        if (twice is not null)
        {
            throw new InvalidOperationException($"Two tools are called \"{twice}\". Give one of them another name.");
        }
    }

    public IReadOnlyList<ToolInfo> All { get; }

    public bool AsksFirst { get; set; } = true;

    public ToolInfo? Find(string name)
    {
        return All.FirstOrDefault((ToolInfo tool) => tool.Name == name);
    }

    public ToolSession Open(AgentId agent, Talk talk)
    {
        AsyncServiceScope scope = scopes.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<CurrentTalk>().Set(talk);
        IEnumerable<ToolInfo> tools = All.Where((ToolInfo tool) => tool.Set.IsFor(agent) && switches.IsOn(tool));
        return new ToolSession(scope, [.. tools], AsksFirst);
    }
}
