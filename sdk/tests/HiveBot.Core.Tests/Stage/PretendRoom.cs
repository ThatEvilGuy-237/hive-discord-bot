using System.Collections.Concurrent;
using HiveBot.Ids;
using HiveBot.Questions;
using HiveBot.Speaking;

namespace HiveBot.Tests.Stage;

public sealed class PretendRoom : IRoom
{
    private readonly ConcurrentQueue<string> said = [];

    public IReadOnlyList<string> Said => [.. said];

    public bool IsLocked { get; set; }

    public Action? WhileItAsks { get; set; }

    public IDisposable ShowTyping()
    {
        return NoTyping.Instance;
    }

    public Task SayAsync(Speech speech, CancellationToken stop)
    {
        if (IsLocked)
        {
            throw new InvalidOperationException("I may not write here.");
        }

        said.Enqueue(speech.AnswerTo is null ? speech.Text : $"[{speech.AnswerTo}] {speech.Text}");
        return Task.CompletedTask;
    }

    public Task<MessageId> AskAsync(OpenQuestion question, CancellationToken stop)
    {
        said.Enqueue($"? {question.Text}");
        WhileItAsks?.Invoke();
        return Task.FromResult(new MessageId("message-7"));
    }

    public Task CloseAsync(OpenQuestion question, string outcome, CancellationToken stop)
    {
        said.Enqueue($"! {outcome}");
        return Task.CompletedTask;
    }
}
