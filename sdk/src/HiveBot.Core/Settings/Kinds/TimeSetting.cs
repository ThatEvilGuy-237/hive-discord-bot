using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Text.Json;

namespace HiveBot.Settings.Kinds;

public sealed class TimeSetting : OwnSetting
{
    private static readonly TimeSpan LongestTime = TimeSpan.FromDays(365);

    private readonly TimeSpan least;
    private readonly TimeSpan most;

    public TimeSetting(PropertyInfo property, SettingAttribute mark, bool mayBeEmpty) : base(property, mark)
    {
        RangeAttribute? range = property.GetCustomAttribute<RangeAttribute>();
        least = range is null ? TimeSpan.Zero : TimeSpan.Parse((string)range.Minimum, CultureInfo.InvariantCulture);
        most = range is null ? LongestTime : TimeSpan.Parse((string)range.Maximum, CultureInfo.InvariantCulture);
        MayBeEmpty = mayBeEmpty;
    }

    public override SettingKind Kind => SettingKind.Time;

    public override bool MayBeEmpty { get; }

    public override double? Least => least.TotalSeconds;

    public override double? Most => most.TotalSeconds;

    public override JsonElement Check(JsonElement given, JsonElement now, IPicks picks)
    {
        if (given.ValueKind == JsonValueKind.Null && MayBeEmpty)
        {
            return given;
        }

        if (given.ValueKind != JsonValueKind.Number || !given.TryGetDouble(out double seconds) || seconds < 0)
        {
            throw Refuse("write how long.");
        }

        return seconds >= least.TotalSeconds && seconds <= most.TotalSeconds
            ? JsonSerializer.SerializeToElement(TimeSpan.FromSeconds(seconds))
            : throw Refuse($"choose something from {Words(least)} to {Words(most)}.");
    }

    public override JsonElement Show(JsonElement kept)
    {
        return kept.ValueKind == JsonValueKind.Null ? kept : JsonSerializer.SerializeToElement(kept.Deserialize<TimeSpan>().TotalSeconds);
    }

    private static string Words(TimeSpan time)
    {
        if (time.TotalSeconds < 60)
        {
            return Count(time.TotalSeconds, "second");
        }

        if (time.TotalMinutes < 60)
        {
            return Count(time.TotalMinutes, "minute");
        }

        return time.TotalHours < 24 ? Count(time.TotalHours, "hour") : Count(time.TotalDays, "day");
    }

    private static string Count(double number, string what)
    {
        string text = number.ToString("0.#", CultureInfo.InvariantCulture);
        return text == "1" ? $"1 {what}" : $"{text} {what}s";
    }
}
