using System.Text.Json.Serialization;
using HiveBot.Ids;

namespace HiveBot.Questions;

public sealed record OpenQuestion(Guid Id, HiveWait Wait, AgentId Agent, Talk Talk, string Text, DateTimeOffset AskedAt)
{
    public bool IsYesOrNo { get; init; }

    public IReadOnlyList<string> Choices { get; init; } = [];

    public MessageId? MessageId { get; init; }

    [JsonIgnore]
    public Place Place => Talk.Place;

    [JsonIgnore]
    public Person Asker => Talk.Person;
}
