using System.Reflection;
using System.Text.Json;

namespace HiveBot.Settings.Kinds;

public sealed class PickSetting(PropertyInfo property, SettingAttribute mark, SettingKind kind, bool isMany) : OwnSetting(property, mark)
{
    private const int MostPicks = 50;
    private const string Id = "id";

    public override SettingKind Kind => kind;

    public override bool IsMany => isMany;

    public override bool MayBeEmpty => true;

    public override JsonElement Check(JsonElement given, JsonElement now, IPicks picks)
    {
        if (!isMany)
        {
            return given.ValueKind == JsonValueKind.Null ? given : Find(given, [now], picks);
        }

        if (given.ValueKind != JsonValueKind.Array || given.GetArrayLength() > MostPicks)
        {
            throw Refuse($"choose at most {MostPicks}.");
        }

        IReadOnlyList<JsonElement> before = [.. now.EnumerateArray()];
        IReadOnlyList<JsonElement> found = [.. given.EnumerateArray().Select((JsonElement one) => Find(one, before, picks))];
        return JsonSerializer.SerializeToElement(found, BotShelf.Json);
    }

    private JsonElement Find(JsonElement wanted, IReadOnlyList<JsonElement> before, IPicks picks)
    {
        string? id = wanted.ValueKind == JsonValueKind.String ? wanted.GetString() : null;
        if (id is not null && picks.Find(kind, id) is IPick pick)
        {
            return JsonSerializer.SerializeToElement(pick, pick.GetType(), BotShelf.Json);
        }

        foreach (JsonElement one in before.Where((JsonElement one) => one.ValueKind == JsonValueKind.Object))
        {
            if (one.GetProperty(Id).GetString() == id)
            {
                return one;
            }
        }

        throw Refuse("that one is not there any more. Choose another one.");
    }
}
