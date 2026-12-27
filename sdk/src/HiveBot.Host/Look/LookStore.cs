using HiveBot.Host.Panel;
using HiveBot.Storage;

namespace HiveBot.Host.Look;

public sealed class LookStore(EngineStorage storage) : IStore, IChanges
{
    private const string Name = "look";

    public event Action? Changed;

    public SavedLook? Now { get; private set; }

    public async Task LoadAsync(CancellationToken stop)
    {
        Now = await storage.ReadAsync<SavedLook>(Name, stop);
    }

    public async Task SaveAsync(SavedLook look, CancellationToken stop)
    {
        if (!look.IsSafe())
        {
            throw new PanelRefusedException("The panel cannot wear this. Choose another design.");
        }

        await storage.WriteAsync(Name, look, stop);
        Now = look;
        Changed?.Invoke();
    }

    public async Task RemoveAsync(CancellationToken stop)
    {
        await storage.RemoveAsync(Name, stop);
        Now = null;
        Changed?.Invoke();
    }
}
