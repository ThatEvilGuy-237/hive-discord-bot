using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.Json;

namespace HiveBot.Settings.Kinds;

public sealed class TimeSetting : SettingField
{
    private static readonly TimeSpan LongestTime = TimeSpan.FromDays(365);

    private readonly TimeSpan least = TimeSpan.Zero;
    private readonly TimeSpan most = LongestTime;

    public TimeSetting(SettingProperty property) : base(property)
    {
        MayBeEmpty = property.MayBeEmpty;
        RangeAttribute? range = property.Range;
        if (range is not null)
        {
            least = TimeSpan.Parse((string)range.Minimum, CultureInfo.InvariantCulture);
            most = TimeSpan.Parse((string)range.Maximum, CultureInfo.InvariantCulture);
        }
    }

    public override SettingKind Kind => SettingKind.Time;

    public override bool MayBeEmpty { get; }

    public override double? Least => least.TotalSeconds;

    public override double? Most => most.TotalSeconds;

    public override JsonElement Check(JsonElement given, JsonElement now, IPickFinder picks)
    {
        if (given.ValueKind == JsonValueKind.Null && MayBeEmpty)
        {
            return given;
        }

        double seconds = ReadSeconds(given);
        if (seconds < least.TotalSeconds || seconds > most.TotalSeconds)
        {
            throw Refuse($"choose something from {SayTime(least)} to {SayTime(most)}.");
        }

        return JsonSerializer.SerializeToElement(TimeSpan.FromSeconds(seconds));
    }

    public override JsonElement Show(JsonElement now)
    {
        if (now.ValueKind == JsonValueKind.Null)
        {
            return now;
        }

        TimeSpan time = now.Deserialize<TimeSpan>();
        return JsonSerializer.SerializeToElement(time.TotalSeconds);
    }

    private static string SayTime(TimeSpan time)
    {
        if (time < TimeSpan.FromMinutes(1))
        {
            return Count(time.TotalSeconds, "second");
        }

        if (time < TimeSpan.FromHours(1))
        {
            return Count(time.TotalMinutes, "minute");
        }

        if (time < TimeSpan.FromDays(1))
        {
            return Count(time.TotalHours, "hour");
        }

        return Count(time.TotalDays, "day");
    }

    private static string Count(double number, string unit)
    {
        string text = number.ToString("0.#", CultureInfo.InvariantCulture);
        return text == "1" ? $"1 {unit}" : $"{text} {unit}s";
    }

    private double ReadSeconds(JsonElement given)
    {
        bool isNumber = given.ValueKind == JsonValueKind.Number;
        bool isTime = isNumber && given.TryGetDouble(out double seconds) && seconds >= 0;
        return isTime ? given.GetDouble() : throw Refuse("write how long.");
    }
}
