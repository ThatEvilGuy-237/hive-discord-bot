using System.Text.Json;
using HiveBot.Storage;
using HiveBot.Texts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace HiveBot.Settings;

public sealed class SettingsFormStore : IStore, IChanges
{
    private const string Name = "own-settings";

    private readonly EngineStorage storage;
    private readonly ILogger<SettingsFormStore> log;
    private readonly Dictionary<Type, SettingsForm> byOwner = [];

    public SettingsFormStore(
        EngineStorage storage,
        IEnumerable<SettingsSet> sets,
        IServiceProvider services,
        ISecretProtector secrets,
        ILogger<SettingsFormStore> log)
    {
        this.storage = storage;
        this.log = log;
        IReadOnlyList<SettingsSet> given = [.. sets];
        IEnumerable<SettingsSet> eachOnce = given.OrderBy((SettingsSet set) => set.Title is null).DistinctBy((SettingsSet set) => set.Type);
        All = [.. eachOnce.Select((SettingsSet set) => new SettingsForm(set, services.GetRequiredService(set.Type), secrets))];
        RefuseTheSameName();
        foreach (SettingsSet set in given)
        {
            RememberOwner(set);
        }
    }

    public event Action? Changed;

    public IReadOnlyList<SettingsForm> All { get; }

    public SettingsForm? Of(Type owner)
    {
        return byOwner.GetValueOrDefault(owner);
    }

    public SettingsForm? Find(string name)
    {
        return All.FirstOrDefault((SettingsForm form) => form.Name == name);
    }

    public async Task LoadAsync(CancellationToken stop)
    {
        SavedSettings saved = await storage.ReadAsync<SavedSettings>(Name, stop) ?? [];
        foreach (SettingsForm form in All)
        {
            IReadOnlyList<SettingField> misfits = form.Open(saved.Of(form));
            foreach (SettingField misfit in misfits)
            {
                log.LogWarning("What was saved for \"{Setting}\" does not fit any more, so the usual value counts.", misfit.Title);
            }
        }
    }

    public async Task SaveAsync(SettingsForm form, IReadOnlyDictionary<string, JsonElement> right, CancellationToken stop)
    {
        form.Use(right);
        await storage.ChangeAsync<SavedSettings>(Name, (SavedSettings? before) => (before ?? []).With(form), stop);
        Changed?.Invoke();
    }

    private void RefuseTheSameName()
    {
        string? twice = SameName.FindIn(All.Select((SettingsForm form) => form.Name));
        if (twice is not null)
        {
            throw new InvalidOperationException($"Two classes keep their settings under the name \"{twice}\". Give one of them another name.");
        }
    }

    private void RememberOwner(SettingsSet set)
    {
        SettingsForm form = All.First((SettingsForm known) => known.Type == set.Type);
        if (set.Owner is null || form.Title is not null)
        {
            return;
        }

        if (!byOwner.TryAdd(set.Owner, form))
        {
            throw new InvalidOperationException(
                $"{set.Owner.Name} asks for two classes with settings. Put them together, or give one a title with AddSettings.");
        }
    }
}
