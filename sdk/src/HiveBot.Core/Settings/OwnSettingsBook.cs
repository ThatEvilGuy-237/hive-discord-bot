using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace HiveBot.Settings;

public sealed class OwnSettingsBook
{
    private const string Name = "own-settings";

    private readonly BotShelf shelf;
    private readonly ILogger<OwnSettingsBook> log;
    private readonly Dictionary<Type, OwnSettings> byOwner = [];

    public OwnSettingsBook(BotShelf shelf, IEnumerable<SettingsSet> sets, IServiceProvider all, ISeal seal, ILogger<OwnSettingsBook> log)
    {
        this.shelf = shelf;
        this.log = log;
        IReadOnlyList<SettingsSet> given = [.. sets];
        IEnumerable<SettingsSet> each = given.OrderBy((SettingsSet one) => one.Title is null).DistinctBy((SettingsSet one) => one.Type);
        All = [.. each.Select((SettingsSet one) => new OwnSettings(one, all.GetRequiredService(one.Type), seal))];
        if (All.GroupBy((OwnSettings one) => one.Name).FirstOrDefault((IGrouping<string, OwnSettings> same) => same.Count() > 1) is IGrouping<string, OwnSettings> twice)
        {
            throw new InvalidOperationException($"Two classes keep their settings under the name \"{twice.Key}\". Give one of them another name.");
        }

        foreach (SettingsSet one in given.Where((SettingsSet one) => one.Owner is not null))
        {
            OwnSettings settings = All.First((OwnSettings known) => known.Type == one.Type);
            if (settings.Title is null && !byOwner.TryAdd(one.Owner!, settings))
            {
                throw new InvalidOperationException($"{one.Owner!.Name} asks for two classes with settings. Put them together, or give one a title with AddSettings.");
            }
        }
    }

    public event Action? Changed;

    public IReadOnlyList<OwnSettings> All { get; }

    public OwnSettings? Of(Type owner)
    {
        return byOwner.GetValueOrDefault(owner);
    }

    public OwnSettings? Find(string name)
    {
        return All.FirstOrDefault((OwnSettings one) => one.Name == name);
    }

    public async Task OpenAsync(CancellationToken stop)
    {
        Dictionary<string, Dictionary<string, JsonElement>> kept = await shelf.ReadAsync<Dictionary<string, Dictionary<string, JsonElement>>>(Name, stop) ?? [];
        foreach (OwnSettings one in All)
        {
            foreach (OwnSetting misfit in one.Open(kept.GetValueOrDefault(one.Name) ?? []))
            {
                log.LogWarning("What was kept for \"{Setting}\" does not fit any more, so the usual value counts.", misfit.Title);
            }
        }
    }

    public async Task SaveAsync(OwnSettings settings, IReadOnlyDictionary<string, JsonElement> right, CancellationToken stop)
    {
        settings.Use(right);
        await shelf.ChangeAsync<Dictionary<string, Dictionary<string, JsonElement>>>(Name, (Dictionary<string, Dictionary<string, JsonElement>>? before) =>
        {
            Dictionary<string, Dictionary<string, JsonElement>> all = before ?? [];
            all[settings.Name] = settings.Chosen();
            return all;
        }, stop);
        Changed?.Invoke();
    }
}
