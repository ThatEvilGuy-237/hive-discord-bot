using HiveBot.DiscordNet.Rooms;
using HiveBot.Questions;

namespace HiveBot.Host.Settings;

public sealed class BotSettingsStore(EngineStorage storage, OwnFaces faces, QuestionDesk questions) : IStore
{
    private const string Name = "settings";

    public BotSettings Now { get; private set; } = new BotSettings();

    public async Task LoadAsync(CancellationToken stop)
    {
        BotSettings? saved = await storage.ReadAsync<BotSettings>(Name, stop);
        Use(saved ?? new BotSettings());
    }

    public async Task ChangeAsync(Func<BotSettings, BotSettings> change, CancellationToken stop)
    {
        BotSettings changed = await storage.ChangeAsync<BotSettings>(Name, (BotSettings? before) => change(before ?? new BotSettings()), stop);
        Use(changed);
    }

    private void Use(BotSettings settings)
    {
        Now = settings;
        faces.AreOn = settings.OwnFaces;
        questions.Rule = settings.Answers;
    }
}
