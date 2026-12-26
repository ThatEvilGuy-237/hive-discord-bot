namespace HiveBot.Channels;

public sealed record ChannelSettings(string Id, string Name, string Agent, SpeakWay Way)
{
    public const string PrivateTalks = "private";

    public string? Server { get; init; }

    public string? ServerName { get; init; }

    public bool ListensAlong { get; init; }

    public bool IsOn { get; init; } = true;

    public bool Hears => ListensAlong || Way == SpeakWay.SomethingToAdd;

    public static ChannelSettings Begin(string id, string name)
    {
        return new ChannelSettings(id, name, string.Empty, SpeakWay.WhenAsked);
    }
}
