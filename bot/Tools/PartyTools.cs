using System.ComponentModel;
using HiveBot;

namespace MyBot.Tools;

public sealed class PartyTools(Talk talk, BotStorage storage, PartySettings settings)
{
    private const string Party = "party";

    [Tool(ReadsOnly = true)]
    [Description("Shows when the party is, what is still needed, and who brings what.")]
    public async Task<string> ShowPartyList()
    {
        IReadOnlyList<string> things = await storage.ListAsync<string>(Party);
        string needed = settings.StillNeeded.Count == 0 ? "nothing" : string.Join(", ", settings.StillNeeded);
        string brought = things.Count == 0 ? "Nobody brings anything yet." : string.Join('\n', things);
        return $"When: {settings.When}\nStill needed: {needed}\n{brought}";
    }

    [Tool]
    [Description("Writes down what the person you talk with brings to the party.")]
    public async Task<string> BringToParty([Description("What they bring, like a bag of crisps.")] string thing)
    {
        await storage.AddAsync(Party, $"{talk.Person.Name}: {thing}");
        return "It is on the list.";
    }
}
