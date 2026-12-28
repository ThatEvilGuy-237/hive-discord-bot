using Hive.Client;
using Microsoft.Extensions.DependencyInjection;

namespace HiveBot.Tools;

public sealed class ToolSession(AsyncServiceScope scope, IReadOnlyList<ToolInfo> tools, bool asksFirst) : IAsyncDisposable
{
    public void GiveTo(HiveRun run)
    {
        foreach (IGrouping<Type, ToolInfo> set in tools.GroupBy((ToolInfo tool) => tool.Set.Type))
        {
            object owner = scope.ServiceProvider.GetRequiredService(set.Key);
            foreach (ToolInfo tool in set)
            {
                tool.GiveTo(run, owner, asksFirst);
            }
        }
    }

    public ValueTask DisposeAsync()
    {
        return scope.DisposeAsync();
    }
}
