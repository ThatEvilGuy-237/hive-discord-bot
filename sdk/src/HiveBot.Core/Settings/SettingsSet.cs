namespace HiveBot.Settings;

public sealed record SettingsSet(Type Type, string? Title = null, Type? Owner = null);
