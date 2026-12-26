using HiveBot.Talking;
using Microsoft.Extensions.DependencyInjection;

namespace HiveBot.Tools;

public sealed class ToolKit
{
    private readonly IServiceScopeFactory scopes;
    private readonly ToolSwitches switches;

    public ToolKit(IServiceScopeFactory scopes, IEnumerable<ToolBox> boxes, ToolSwitches switches)
    {
        this.scopes = scopes;
        this.switches = switches;
        All = [.. boxes.SelectMany(OwnTool.In)];
        IGrouping<string, OwnTool>? twice = All.GroupBy((OwnTool tool) => tool.Name).FirstOrDefault((IGrouping<string, OwnTool> same) => same.Count() > 1);
        if (twice is not null)
        {
            throw new InvalidOperationException($"Two tools are called \"{twice.Key}\". Give one of them another name.");
        }
    }

    public IReadOnlyList<OwnTool> All { get; }

    public OwnTool? Find(string name)
    {
        return All.FirstOrDefault((OwnTool tool) => tool.Name == name);
    }

    public ToolHands Open(string agent, Talk talk)
    {
        AsyncServiceScope scope = scopes.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<CurrentTalk>().Is(talk);
        return new ToolHands(scope, [.. All.Where((OwnTool tool) => tool.Box.IsFor(agent) && switches.IsOn(tool))]);
    }
}
