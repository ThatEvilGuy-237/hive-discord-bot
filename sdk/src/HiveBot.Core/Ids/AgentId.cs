using System.Text.Json.Serialization;

namespace HiveBot.Ids;

[JsonConverter(typeof(TextIdConverter<AgentId>))]
public sealed record AgentId(string Text) : ITextId<AgentId>
{
    public static AgentId Of(string text)
    {
        return new AgentId(text);
    }

    public override string ToString()
    {
        return Text;
    }
}
