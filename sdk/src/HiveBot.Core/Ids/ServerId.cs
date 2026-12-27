using System.Text.Json.Serialization;

namespace HiveBot.Ids;

[JsonConverter(typeof(TextIdConverter<ServerId>))]
public sealed record ServerId(string Text) : ITextId<ServerId>
{
    public static ServerId Of(string text)
    {
        return new ServerId(text);
    }

    public override string ToString()
    {
        return Text;
    }
}
