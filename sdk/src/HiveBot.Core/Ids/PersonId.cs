using System.Text.Json.Serialization;

namespace HiveBot.Ids;

[JsonConverter(typeof(TextIdConverter<PersonId>))]
public sealed record PersonId(string Text) : ITextId<PersonId>
{
    public static PersonId Of(string text)
    {
        return new PersonId(text);
    }

    public override string ToString()
    {
        return Text;
    }
}
