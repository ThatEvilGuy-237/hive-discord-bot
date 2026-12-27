using HiveBot.Listening;

namespace HiveBot.Speaking;

public sealed record Turn(IReadOnlyList<WaitingMessage> Before, WaitingMessage Asked)
{
    public WaitingMessage InOneMessage()
    {
        IEnumerable<string> texts = Before.Append(Asked).Select((WaitingMessage message) => message.Message.Text);
        HeardMessage everything = Asked.Message with { Text = string.Join('\n', texts) };
        return Asked with { Message = everything };
    }
}
