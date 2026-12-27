using System.Text.Json;

namespace HiveBot.Settings.Kinds;

public sealed class PickSetting(SettingProperty property, SettingKind kind, bool isMany) : SettingField(property)
{
    private const int MostPicks = 50;
    private const string Id = "id";

    public override SettingKind Kind => kind;

    public override bool IsMany => isMany;

    public override bool MayBeEmpty => true;

    public override JsonElement Check(JsonElement given, JsonElement now, IPickFinder picks)
    {
        if (isMany)
        {
            return CheckMany(given, now, picks);
        }

        return given.ValueKind == JsonValueKind.Null ? given : Find(given, [now], picks);
    }

    private static bool HasId(JsonElement pick, string? id)
    {
        return pick.ValueKind == JsonValueKind.Object && pick.GetProperty(Id).GetString() == id;
    }

    private JsonElement CheckMany(JsonElement given, JsonElement now, IPickFinder picks)
    {
        if (given.ValueKind != JsonValueKind.Array || given.GetArrayLength() > MostPicks)
        {
            throw Refuse($"choose at most {MostPicks}.");
        }

        IReadOnlyList<JsonElement> before = [.. now.EnumerateArray()];
        IEnumerable<JsonElement> found = given.EnumerateArray().Select((JsonElement wanted) => Find(wanted, before, picks));
        return JsonSerializer.SerializeToElement(found.ToList(), BotStorage.Json);
    }

    private JsonElement Find(JsonElement wanted, IReadOnlyList<JsonElement> before, IPickFinder picks)
    {
        string? id = wanted.ValueKind == JsonValueKind.String ? wanted.GetString() : null;
        IPickable? pick = id is null ? null : picks.Find(kind, id);
        if (pick is not null)
        {
            return JsonSerializer.SerializeToElement(pick, pick.GetType(), BotStorage.Json);
        }

        foreach (JsonElement known in before)
        {
            if (HasId(known, id))
            {
                return known;
            }
        }

        throw Refuse("that one is not there any more. Choose another one.");
    }
}
