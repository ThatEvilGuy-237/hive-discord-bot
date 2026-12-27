using HiveBot.Listening;

namespace HiveBot.Speaking;

public sealed record Turn(IReadOnlyList<HeardMessage> Before, WaitingMessage Asked)
{
    public WaitingMessage InOneMessage()
    {
        IEnumerable<string> texts = Before.Append(Asked.Message).Select((HeardMessage message) => message.Text);
        HeardMessage everything = Asked.Message with { Text = string.Join('\n', texts) };
        return Asked with { Message = everything };
    }
}
