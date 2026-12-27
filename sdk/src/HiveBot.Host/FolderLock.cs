namespace HiveBot.Host;

public sealed class FolderLock : IDisposable
{
    private const string Name = ".lock";

    private readonly FileStream held;

    private FolderLock(FileStream held)
    {
        this.held = held;
    }

    public static FolderLock? Take(string folder)
    {
        try
        {
            return new FolderLock(new FileStream(Path.Combine(folder, Name), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None));
        }
        catch (IOException)
        {
            return null;
        }
    }

    public void Dispose()
    {
        held.Dispose();
    }
}
