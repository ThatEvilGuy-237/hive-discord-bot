using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.Json;

namespace HiveBot.Settings.Kinds;

public sealed class NumberSetting : SettingField
{
    private const double BiggestInABrowser = 9_007_199_254_740_991;

    private readonly bool isWhole;
    private readonly double lowest;
    private readonly double highest;

    public NumberSetting(SettingProperty property) : base(property)
    {
        double biggest = property.IsOne<int>() ? int.MaxValue : BiggestInABrowser;
        isWhole = IsWhole(property);
        MayBeEmpty = property.MayBeEmpty;
        RangeAttribute? range = property.Range;
        if (range is not null)
        {
            Least = Convert.ToDouble(range.Minimum, CultureInfo.InvariantCulture);
            Most = Convert.ToDouble(range.Maximum, CultureInfo.InvariantCulture);
        }

        lowest = Least ?? -biggest;
        highest = Most ?? biggest;
    }

    public override SettingKind Kind => isWhole ? SettingKind.WholeNumber : SettingKind.Number;

    public override bool MayBeEmpty { get; }

    public override double? Least { get; }

    public override double? Most { get; }

    public static bool Fits(SettingProperty property)
    {
        return IsWhole(property) || property.IsOne<double>() || property.IsOne<decimal>();
    }

    public override JsonElement Check(JsonElement given, JsonElement now, IPickFinder picks)
    {
        if (given.ValueKind == JsonValueKind.Null && MayBeEmpty)
        {
            return given;
        }

        double number = ReadNumber(given);
        if (number < lowest || number > highest)
        {
            throw Refuse(Least is null ? "this number is too big." : $"choose a number from {Least} to {Most}.");
        }

        return isWhole ? JsonSerializer.SerializeToElement((long)number) : JsonSerializer.SerializeToElement(number);
    }

    private static bool IsWhole(SettingProperty property)
    {
        return property.IsOne<int>() || property.IsOne<long>();
    }

    private double ReadNumber(JsonElement given)
    {
        bool isNumber = given.ValueKind == JsonValueKind.Number;
        double number = isNumber && given.TryGetDouble(out double read) ? read : double.NaN;
        bool fits = isWhole ? number == Math.Floor(number) : double.IsFinite(number);
        return fits ? number : throw Refuse(isWhole ? "write a whole number." : "write a number.");
    }
}
