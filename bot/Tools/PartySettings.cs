using HiveBot;

namespace MyBot.Tools;

public sealed class PartySettings
{
    [Setting("When is the party?")]
    public string When { get; set; } = "Friday at eight";

    [Setting("What is still needed?", "Your agents tell people about it.")]
    public List<string> StillNeeded { get; set; } = ["drinks", "music"];
}
