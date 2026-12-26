namespace HiveBot;

public interface IChanges
{
    event Action? Changed;
}
