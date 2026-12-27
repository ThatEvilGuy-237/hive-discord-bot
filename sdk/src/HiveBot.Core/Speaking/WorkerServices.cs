using HiveBot.Context;
using HiveBot.Diaries;
using HiveBot.Hive;
using HiveBot.Questions;
using Microsoft.Extensions.Logging;

namespace HiveBot.Speaking;

public sealed record WorkerServices(
    IHive Hive,
    QuestionStore Questions,
    Diary Diary,
    BotWords Words,
    TimeProvider Time,
    Lazy<IPlaces> Places,
    ILogger<PlaceWorker> Log);
