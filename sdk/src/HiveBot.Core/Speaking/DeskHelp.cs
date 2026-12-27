using HiveBot.Diaries;
using HiveBot.Hive;
using HiveBot.Questions;
using HiveBot.Talking;
using Microsoft.Extensions.Logging;

namespace HiveBot.Speaking;

public sealed record DeskHelp(
    IHive Hive,
    QuestionStore Questions,
    Diary Diary,
    BotWords Words,
    TimeProvider Time,
    Lazy<IPlaces> Places,
    ILogger<PlaceDesk> Log);
