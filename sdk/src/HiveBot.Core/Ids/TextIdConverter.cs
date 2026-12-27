using System.Text.Json;
using System.Text.Json.Serialization;

namespace HiveBot.Ids;

public sealed class TextIdConverter<TId> : JsonConverter<TId> where TId : class, ITextId<TId>
{
    public override TId? Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
    {
        string? text = reader.GetString();
        return text is null ? null : TId.Of(text);
    }

    public override void Write(Utf8JsonWriter writer, TId id, JsonSerializerOptions options)
    {
        writer.WriteStringValue(id.Text);
    }
}
