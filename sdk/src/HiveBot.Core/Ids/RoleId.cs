using System.Text.Json.Serialization;

namespace HiveBot.Ids;

[JsonConverter(typeof(TextIdConverter<RoleId>))]
public sealed record RoleId(string Text) : ITextId<RoleId>
{
    public static RoleId Of(string text)
    {
        return new RoleId(text);
    }

    public override string ToString()
    {
        return Text;
    }
}
