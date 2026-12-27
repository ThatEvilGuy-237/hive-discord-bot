using PretendDiscord.Payloads;

namespace PretendDiscord.World;

public sealed class Post(string id, string room, string author, string content)
{
    public string Id { get; } = id;

    public string Room { get; } = room;

    public string Author { get; } = author;

    public string Content { get; private set; } = content;

    public string? AnswerTo { get; set; }

    public bool IsHidden { get; set; }

    public IReadOnlyList<RowPayload> Components { get; private set; } = [];

    public MentionRulesPayload? Mentions { get; private set; }

    public IReadOnlyList<Button> Buttons =>
    [
        .. Components.SelectMany((RowPayload row) => row.Components).Select((ButtonPayload payload) => new Button(payload.Label ?? string.Empty, payload.CustomId ?? string.Empty)),
    ];

    public void Take(SaidPayload said)
    {
        Content = said.Content ?? Content;
        Components = said.Components ?? Components;
        Mentions = said.AllowedMentions ?? Mentions;
        AnswerTo = said.MessageReference?.MessageId ?? AnswerTo;
    }
}
