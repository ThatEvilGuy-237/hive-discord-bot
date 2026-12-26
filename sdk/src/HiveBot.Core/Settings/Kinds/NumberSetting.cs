using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Text.Json;

namespace HiveBot.Settings.Kinds;

public sealed class NumberSetting : OwnSetting
{
    private const double BiggestLong = 9_007_199_254_740_991;

    private readonly bool isWhole;
    private readonly double biggest;

    public NumberSetting(PropertyInfo property, SettingAttribute mark, Type type, bool mayBeEmpty) : base(property, mark)
    {
        isWhole = type == typeof(int) || type == typeof(long);
        biggest = type == typeof(int) ? int.MaxValue : BiggestLong;
        MayBeEmpty = mayBeEmpty;
        if (property.GetCustomAttribute<RangeAttribute>() is RangeAttribute range)
        {
            Least = Convert.ToDouble(range.Minimum, CultureInfo.InvariantCulture);
            Most = Convert.ToDouble(range.Maximum, CultureInfo.InvariantCulture);
        }
    }

    public override SettingKind Kind => isWhole ? SettingKind.WholeNumber : SettingKind.Number;

    public override bool MayBeEmpty { get; }

    public override double? Least { get; }

    public override double? Most { get; }

    public override JsonElement Check(JsonElement given, JsonElement now, IPicks picks)
    {
        if (given.ValueKind == JsonValueKind.Null && MayBeEmpty)
        {
            return given;
        }

        if (given.ValueKind != JsonValueKind.Number || !given.TryGetDouble(out double number) || (isWhole && number != Math.Floor(number)))
        {
            throw Refuse(isWhole ? "write a whole number." : "write a number.");
        }

        if (number < (Least ?? -biggest) || number > (Most ?? biggest))
        {
            throw Refuse(Least is null ? "this number is too big." : $"choose a number from {Least} to {Most}.");
        }

        return isWhole ? JsonSerializer.SerializeToElement((long)number) : JsonSerializer.SerializeToElement(number);
    }
}
