namespace HiveBot.Tests.Stage;

public sealed class TestFolder : IAsyncDisposable
{
    private const int MostTries = 40;

    public string FullName { get; } = Directory.CreateTempSubdirectory("hive-bot-test-").FullName;

    public async ValueTask DisposeAsync()
    {
        for (int tries = 1; Directory.Exists(FullName); tries += 1)
        {
            try
            {
                Directory.Delete(FullName, true);
            }
            catch (IOException) when (tries < MostTries)
            {
                await Task.Delay(50);
            }
        }
    }
}
