using HiveBot.Host.Panel.Fields;

namespace HiveBot.Host.Panel.Settings;

public sealed record SettingsCard(string Name, string Title, IReadOnlyList<FieldView> Settings);
