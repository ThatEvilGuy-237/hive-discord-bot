using Hive.Client;
using Microsoft.Extensions.DependencyInjection;

namespace HiveBot.Tools;

public sealed class ToolHands(AsyncServiceScope scope, IReadOnlyList<OwnTool> tools) : IAsyncDisposable
{
    public void GiveTo(HiveRun run)
    {
        foreach (IGrouping<Type, OwnTool> box in tools.GroupBy((OwnTool tool) => tool.Box.Type))
        {
            object owner = scope.ServiceProvider.GetRequiredService(box.Key);
            foreach (OwnTool tool in box)
            {
                tool.GiveTo(run, owner);
            }
        }
    }

    public ValueTask DisposeAsync()
    {
        return scope.DisposeAsync();
    }
}
