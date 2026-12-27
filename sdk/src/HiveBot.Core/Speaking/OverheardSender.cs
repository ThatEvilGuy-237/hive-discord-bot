using Hive.Client;
using HiveBot.Diaries;
using HiveBot.Hive;
using HiveBot.Ids;
using HiveBot.Listening;

namespace HiveBot.Speaking;

public sealed class OverheardSender(Place place, BotTiming timing, WorkerServices services, PlaceDiary diary)
{
    private const int MessagesAtOnce = 100;

    public DateTimeOffset? At { get; private set; }

    public void Schedule(DateTimeOffset heardAt)
    {
        At ??= heardAt + timing.SendOverheardAfter;
    }

    public void Cancel()
    {
        At = null;
    }

    public async Task SendAsync(IReadOnlyList<WaitingMessage> overheard, CancellationToken stop)
    {
        At = null;
        if (overheard.Count == 0)
        {
            return;
        }

        AgentId agent = overheard[^1].Agent;
        IEnumerable<HeardMessage> messages = overheard.Select((WaitingMessage waiting) => waiting.Message);
        try
        {
            foreach (HeardMessage[] some in messages.Chunk(MessagesAtOnce))
            {
                await services.Hive.HearAsync(agent, place, some, stop);
            }
        }
        catch (Exception problem) when (problem is HiveRefusedException or HiveUnreachableException or NoHiveException)
        {
            await diary.WriteAsync(DiaryKind.WentWrong, problem.Message);
        }
    }
}
