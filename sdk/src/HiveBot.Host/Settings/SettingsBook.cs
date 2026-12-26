namespace HiveBot.Host.Settings;

public sealed class SettingsBook(BotShelf shelf)
{
    private const string Name = "settings";

    public BotSettings Now { get; private set; } = new BotSettings();

    public async Task OpenAsync(CancellationToken stop)
    {
        Now = await shelf.ReadAsync<BotSettings>(Name, stop) ?? new BotSettings();
    }

    public async Task ChangeAsync(Func<BotSettings, BotSettings> change, CancellationToken stop)
    {
        Now = await shelf.ChangeAsync<BotSettings>(Name, (BotSettings? before) => change(before ?? new BotSettings()), stop);
    }
}
