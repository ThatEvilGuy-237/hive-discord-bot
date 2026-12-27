using System.Text.Json.Serialization;

namespace HiveBot.Ids;

[JsonConverter(typeof(TextIdConverter<PlaceId>))]
public sealed record PlaceId(string Text) : ITextId<PlaceId>
{
    public static PlaceId PrivateTalks { get; } = new PlaceId("private");

    public static PlaceId Of(string text)
    {
        return new PlaceId(text);
    }

    public override string ToString()
    {
        return Text;
    }
}
