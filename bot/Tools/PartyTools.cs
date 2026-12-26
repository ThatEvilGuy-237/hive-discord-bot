using System.ComponentModel;
using HiveBot;

namespace MyBot.Tools;

public sealed class PartyTools(Talk talk, BotShelf shelf)
{
    private const string List = "party";

    [Tool(ReadsOnly = true)]
    [Description("Shows who brings what to the party.")]
    public async Task<string> ShowPartyList()
    {
        List<string> things = await shelf.ReadAsync<List<string>>(List) ?? [];
        return things.Count == 0 ? "Nobody brings anything yet." : string.Join('\n', things);
    }

    [Tool]
    [Description("Writes down what the person you talk with brings to the party.")]
    public async Task<string> BringToParty([Description("What they bring, like a bag of crisps.")] string thing)
    {
        await shelf.ChangeAsync<List<string>>(List, (List<string>? things) => [.. things ?? [], $"{talk.Person.Name}: {thing}"]);
        return "It is on the list.";
    }
}
