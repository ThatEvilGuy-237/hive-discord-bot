using HiveBot;

namespace MyBot.Commands;

public sealed class AskSettings
{
    [Setting("Who answers where no agent talks?", "Without one, /ask only works in the channels of your agents.")]
    public Agent? Elsewhere { get; set; }
}
