using HiveBot.Settings;

namespace HiveBot;

public sealed record Role(string Id, string Name) : IPickable;
