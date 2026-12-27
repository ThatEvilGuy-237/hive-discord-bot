using HiveBot.Settings;

namespace HiveBot;

public sealed record Agent(string Id, string Name) : IPickable;
