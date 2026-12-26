using System.ComponentModel;

namespace HiveBot.Tests.Stage;

public sealed class PartyTools(Talk talk, BotShelf shelf)
{
    [Tool(ReadsOnly = true)]
    [Description("Shows who brings what.")]
    public async Task<string> ShowPartyListAsync()
    {
        List<string> list = await shelf.ReadAsync<List<string>>("party") ?? [];
        return list.Count == 0 ? "Nobody brings anything yet." : string.Join(", ", list);
    }

    [Tool]
    [Description("Puts something on the list.")]
    public async Task<string> BringToParty([Description("What, like crisps.")] string thing)
    {
        await shelf.ChangeAsync<List<string>>("party", (List<string>? list) => [.. list ?? [], $"{talk.Person.Name}: {thing}"]);
        return "It is on the list.";
    }
}
