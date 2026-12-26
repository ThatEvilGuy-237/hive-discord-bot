using System.Text.Json;

namespace HiveBot.Host.Panel.Commands;

public sealed record ToolBody(bool IsOn, IReadOnlyDictionary<string, JsonElement>? Settings);
