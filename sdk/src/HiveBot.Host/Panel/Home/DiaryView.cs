using HiveBot.Diaries;
using HiveBot.Ids;

namespace HiveBot.Host.Panel.Home;

public sealed record DiaryView(
    long Number,
    DateTimeOffset At,
    DiaryKind Kind,
    string Text,
    PlaceId? Place,
    string? PlaceName,
    string? Agent,
    string? Person,
    int Times,
    string? Page);
