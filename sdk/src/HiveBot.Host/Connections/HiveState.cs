namespace HiveBot.Host.Connections;

public sealed record HiveState(bool IsOn, string? Host = null, string? Problem = null);
