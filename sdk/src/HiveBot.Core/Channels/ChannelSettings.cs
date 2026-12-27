using HiveBot.Ids;

namespace HiveBot.Channels;

public sealed record ChannelSettings(PlaceId Id, string Name, AgentId Agent, SpeakWay Way)
{
    public ServerId? Server { get; init; }

    public string? ServerName { get; init; }

    public bool ListensAlong { get; init; }

    public bool IsOn { get; init; } = true;

    public bool Hears => ListensAlong || Way == SpeakWay.SomethingToAdd;

    public static ChannelSettings Begin(PlaceId id, string name, AgentId agent)
    {
        return new ChannelSettings(id, name, agent, SpeakWay.WhenAsked);
    }
}
