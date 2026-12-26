namespace HiveBot.Tools;

public sealed class ToolSwitches(EngineShelf shelf) : IBook, IChanges
{
    private readonly ShelfList<string> off = new ShelfList<string>(shelf, "tools-off");

    public event Action? Changed;

    public Task OpenAsync(CancellationToken stop)
    {
        return off.OpenAsync(stop);
    }

    public bool IsOn(OwnTool tool)
    {
        return !off.All.Contains(tool.Name);
    }

    public async Task TurnAsync(OwnTool tool, bool isOn, CancellationToken stop)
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
