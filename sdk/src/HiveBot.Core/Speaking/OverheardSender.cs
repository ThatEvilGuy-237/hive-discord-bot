using Hive.Client;
using HiveBot.Diaries;
using HiveBot.Hive;
using HiveBot.Listening;

namespace HiveBot.Speaking;

public sealed class OverheardSender(Place place, BotTiming timing, WorkerServices services, PlaceDiary diary)
{
    private const int LinesAtOnce = 100;

    public DateTimeOffset? At { get; private set; }

    public void Plan(DateTimeOffset heardAt)
    {
        At ??= heardAt + timing.SendOverheardAfter;
    }

    public void Cancel()
    {
        At = null;
    }

    public async Task SendAsync(IReadOnlyList<HeardMessage> heard, CancellationToken stop)
    {
        At = null;
        try
        {
            foreach (HeardMessage[] some in heard.Chunk(LinesAtOnce))
            {
                await services.Hive.HearAsync(diary.Agent, place, some, stop);
            }
        }
        catch (Exception problem) when (problem is HiveRefusedException or HiveUnreachableException or NoHiveException)
        {
            await diary.WriteAsync(DiaryKind.WentWrong, problem.Message);
        }
    }
}
