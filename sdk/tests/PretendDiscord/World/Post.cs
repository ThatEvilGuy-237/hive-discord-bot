using System.Text.Json.Nodes;

namespace PretendDiscord.World;

public sealed class Post(string id, string room, string author, string content)
{
    public string Id { get; } = id;

    public string Room { get; } = room;

    public string Author { get; } = author;

    public string Content { get; set; } = content;

    public string? AnswerTo { get; set; }

    public bool IsHidden { get; set; }

    public JsonArray Components { get; set; } = [];

    public JsonNode? Mentions { get; set; }

    public IReadOnlyList<(string Label, string Name)> Buttons =>
    [
        .. Components.SelectMany((JsonNode? row) => row!["components"]!.AsArray()).Select((JsonNode? button) => ((string)button!["label"]!, (string)button["custom_id"]!)),
    ];
}
