namespace HiveBot.Host;

public sealed class FolderHold : IDisposable
{
    private const string Name = ".lock";

    private readonly FileStream held;

    private FolderHold(FileStream held)
    {
        this.held = held;
    }

    public static FolderHold? Take(string folder)
    {
        try
        {
            return new FolderHold(new FileStream(Path.Combine(folder, Name), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None));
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
