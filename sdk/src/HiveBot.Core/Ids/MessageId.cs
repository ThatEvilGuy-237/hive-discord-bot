using System.Text.Json.Serialization;

namespace HiveBot.Ids;

[JsonConverter(typeof(TextIdConverter<MessageId>))]
public sealed record MessageId(string Text) : ITextId<MessageId>
{
    public static MessageId Of(string text)
    {
        return new MessageId(text);
    }

    public override string ToString()
    {
        return Text;
    }
}
