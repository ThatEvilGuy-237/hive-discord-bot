using Hive.Client;
using Microsoft.Extensions.DependencyInjection;

namespace HiveBot.Tools;

public sealed class ToolSession(AsyncServiceScope scope, IReadOnlyList<ToolInfo> tools) : IAsyncDisposable
{
    public void GiveTo(HiveRun run)
    {
        foreach (IGrouping<Type, ToolInfo> set in tools.GroupBy((ToolInfo tool) => tool.Set.Type))
        {
            object owner = scope.ServiceProvider.GetRequiredService(set.Key);
            foreach (ToolInfo tool in set)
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
