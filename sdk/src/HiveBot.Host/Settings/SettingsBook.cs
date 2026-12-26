using HiveBot.DiscordNet.Rooms;
using HiveBot.Questions;

namespace HiveBot.Host.Settings;

public sealed class SettingsBook(EngineShelf shelf, OwnFaces faces, QuestionDesk questions) : IBook
{
    private const string Name = "settings";

    public BotSettings Now { get; private set; } = new BotSettings();

    public async Task OpenAsync(CancellationToken stop)
    {
        BotSettings? saved = await shelf.ReadAsync<BotSettings>(Name, stop);
        Use(saved ?? new BotSettings());
    }

    public async Task ChangeAsync(Func<BotSettings, BotSettings> change, CancellationToken stop)
    {
        BotSettings changed = await shelf.ChangeAsync<BotSettings>(Name, (BotSettings? before) => change(before ?? new BotSettings()), stop);
        Use(changed);
    }

    private void Use(BotSettings settings)
    {
        Now = settings;
        faces.AreOn = settings.OwnFaces;
        questions.Rule = settings.Answers;
    }
}
