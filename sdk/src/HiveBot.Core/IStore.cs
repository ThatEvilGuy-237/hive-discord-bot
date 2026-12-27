namespace HiveBot;

public interface IStore
{
    Task LoadAsync(CancellationToken stop);
}
