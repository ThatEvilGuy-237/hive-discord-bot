using HiveBot.Ids;
using HiveBot.Questions;

namespace HiveBot.Speaking;

public sealed class CapturingRoom(IRoom real) : IRoom
{
    private readonly TaskCompletionSource<string> caught = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);

    public Task<string> Answer => caught.Task;

    public IDisposable ShowTyping()
    {
        return NoTyping.Instance;
    }

    public Task SayAsync(Speech speech, CancellationToken stop)
    {
        return caught.TrySetResult(speech.Text) ? Task.CompletedTask : real.SayAsync(speech, stop);
    }

    public Task<MessageId> AskAsync(OpenQuestion question, CancellationToken stop)
    {
        return real.AskAsync(question, stop);
    }

    public Task CloseAsync(OpenQuestion question, string outcome, CancellationToken stop)
    {
        return real.CloseAsync(question, outcome, stop);
    }
}
