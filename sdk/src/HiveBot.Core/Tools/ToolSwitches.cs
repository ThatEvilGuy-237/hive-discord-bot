using HiveBot.Storage;

namespace HiveBot.Tools;

public sealed class ToolSwitches(EngineStorage storage) : IStore, IChanges
{
    private readonly StoredList<string> off = new StoredList<string>(storage, "tools-off");

    public event Action? Changed;

    public Task LoadAsync(CancellationToken stop)
    {
        return off.LoadAsync(stop);
    }

    public bool IsOn(ToolInfo tool)
    {
        return !off.All.Contains(tool.Name);
    }

    public async Task TurnAsync(ToolInfo tool, bool isOn, CancellationToken stop)
    {
        if (isOn)
        {
            await off.RemoveAsync((string name) => name == tool.Name, stop);
        }
        else
        {
            await off.PutAsync(tool.Name, (string name) => name == tool.Name, stop);
        }

        Changed?.Invoke();
    }
}
