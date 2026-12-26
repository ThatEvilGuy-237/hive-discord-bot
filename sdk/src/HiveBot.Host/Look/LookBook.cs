using HiveBot.Host.Panel;

namespace HiveBot.Host.Look;

public sealed class LookBook(EngineShelf shelf) : IBook, IChanges
{
    private const string Name = "look";

    public event Action? Changed;

    public SavedLook? Now { get; private set; }

    public async Task OpenAsync(CancellationToken stop)
    {
        Now = await shelf.ReadAsync<SavedLook>(Name, stop);
    }

    public async Task SaveAsync(SavedLook look, CancellationToken stop)
    {
        if (!look.IsSafe())
        {
            throw new PanelRefusedException("The panel cannot wear this. Choose another design.");
        }

        await shelf.WriteAsync(Name, look, stop);
        Now = look;
        Changed?.Invoke();
    }

    public async Task RemoveAsync(CancellationToken stop)
    {
        await shelf.RemoveAsync(Name, stop);
        Now = null;
        Changed?.Invoke();
    }
}
