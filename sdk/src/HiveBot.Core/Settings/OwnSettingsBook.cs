using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace HiveBot.Settings;

public sealed class OwnSettingsBook : IBook, IChanges
{
    private const string Name = "own-settings";

    private readonly EngineShelf shelf;
    private readonly ILogger<OwnSettingsBook> log;
    private readonly Dictionary<Type, OwnSettings> byOwner = [];

    public OwnSettingsBook(EngineShelf shelf, IEnumerable<SettingsSet> sets, IServiceProvider services, ISeal seal, ILogger<OwnSettingsBook> log)
    {
        this.shelf = shelf;
        this.log = log;
        IReadOnlyList<SettingsSet> given = [.. sets];
        IEnumerable<SettingsSet> eachOnce = given.OrderBy((SettingsSet set) => set.Title is null).DistinctBy((SettingsSet set) => set.Type);
        All = [.. eachOnce.Select((SettingsSet set) => new OwnSettings(set, services.GetRequiredService(set.Type), seal))];
        RefuseTheSameName();
        foreach (SettingsSet set in given)
        {
            RememberOwner(set);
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
        return All.FirstOrDefault((OwnSettings settings) => settings.Name == name);
    }

    public async Task OpenAsync(CancellationToken stop)
    {
        KeptSettings kept = await shelf.ReadAsync<KeptSettings>(Name, stop) ?? [];
        foreach (OwnSettings settings in All)
        {
            IReadOnlyList<OwnSetting> misfits = settings.Open(kept.Of(settings));
            foreach (OwnSetting misfit in misfits)
            {
                log.LogWarning("What was kept for \"{Setting}\" does not fit any more, so the usual value counts.", misfit.Title);
            }
        }
    }

    public async Task SaveAsync(OwnSettings settings, IReadOnlyDictionary<string, JsonElement> right, CancellationToken stop)
    {
        settings.Use(right);
        await shelf.ChangeAsync<KeptSettings>(Name, (KeptSettings? before) => (before ?? []).With(settings), stop);
        Changed?.Invoke();
    }

    private void RefuseTheSameName()
    {
        IGrouping<string, OwnSettings>? twice = All.GroupBy((OwnSettings settings) => settings.Name).FirstOrDefault((IGrouping<string, OwnSettings> same) => same.Count() > 1);
        if (twice is not null)
        {
            throw new InvalidOperationException($"Two classes keep their settings under the name \"{twice.Key}\". Give one of them another name.");
        }
    }

    private void RememberOwner(SettingsSet set)
    {
        OwnSettings settings = All.First((OwnSettings known) => known.Type == set.Type);
        if (set.Owner is null || settings.Title is not null)
        {
            return;
        }

        if (!byOwner.TryAdd(set.Owner, settings))
        {
            throw new InvalidOperationException($"{set.Owner.Name} asks for two classes with settings. Put them together, or give one a title with AddSettings.");
        }
    }
}
