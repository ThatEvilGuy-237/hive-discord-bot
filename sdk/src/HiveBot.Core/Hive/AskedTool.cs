using System.Text;
using System.Text.Json;
using Hive.Contracts.Runs.Events;
using HiveBot.Texts;

namespace HiveBot.Hive;

public sealed class AskedTool
{
    private const string Choices = "choices";
    private const int LongestArgument = 300;

    private readonly string name;
    private readonly IReadOnlyDictionary<string, JsonElement> arguments;

    public AskedTool(ToolView tool)
    {
        name = tool.Name;
        arguments = ReadArguments(tool.Arguments);
    }

    public string Describe()
    {
        StringBuilder text = new StringBuilder($"**{name.ToSentence()}**");
        foreach ((string argument, JsonElement value) in arguments)
        {
            text.Append($"\n{argument.ToSentence()}: {value.ToString().Shorten(LongestArgument)}");
        }

        return text.ToString();
    }

    public IReadOnlyList<string> ReadChoices()
    {
        if (!arguments.TryGetValue(Choices, out JsonElement choices) || choices.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        IEnumerable<JsonElement> texts = choices.EnumerateArray().Where((JsonElement choice) => choice.ValueKind == JsonValueKind.String);
        return [.. texts.Select((JsonElement choice) => choice.ToString())];
    }

    private static Dictionary<string, JsonElement> ReadArguments(JsonElement? given)
    {
        if (given is not JsonElement { ValueKind: JsonValueKind.Object } arguments)
        {
            return [];
        }

        return arguments.EnumerateObject().ToDictionary((JsonProperty argument) => argument.Name, (JsonProperty argument) => argument.Value);
    }
}
