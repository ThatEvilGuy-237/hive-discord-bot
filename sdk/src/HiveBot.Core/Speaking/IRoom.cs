using HiveBot.Questions;

namespace HiveBot.Speaking;

public interface IRoom
{
    IDisposable ShowTyping();

    Task SayAsync(Speech speech, CancellationToken stop);

    Task<string> AskAsync(OpenQuestion question, CancellationToken stop);

    Task CloseAsync(OpenQuestion question, string outcome, CancellationToken stop);
}
