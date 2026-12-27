namespace HiveBot.Storage;

public interface IStore
{
    Task LoadAsync(CancellationToken stop);
}
