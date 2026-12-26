namespace HiveBot;

public interface IBook
{
    Task OpenAsync(CancellationToken stop);
}
