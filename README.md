# Hive Discord Bot

The start of your own Discord bot. The bot is the mouth, the agents live in [the Hive](https://thehive.thatevilguy.com): they think there, and they remember there.

* **A panel in the browser** where you connect channels, make agents and see what the bot did.
* **Three ways to speak**: only when asked, always, or by itself when it has something to add.
* **Your own tools and commands** are ordinary C# methods.
* **Settings draw themselves**: put `[Setting("...")]` on a property, and the panel has a field for it.
* **A practice room**, so you can try everything before anybody on Discord sees it.

## Start it

You need .NET 10 and Node 22 or newer.

```bash
./start.sh
```

It prints a link. Open it, and the panel takes you through the rest: a password, the key of your Hive, your bot on Discord, its first channel.

No bot on Discord yet? Press "Later" there. The practice room works without it.

## Make it yours

`bot/` is your bot, and the only folder you have to read.

| Look at | To |
| --- | --- |
| `bot/Program.cs` | see everything that your bot can do, in one list |
| `bot/Tools/PartyTools.cs` | give your agents a tool of your own |
| `bot/Commands/RollCommand.cs` | make a command like `/roll` |
| `bot/Commands/RollSettings.cs` | give it settings that you change in the panel |
| `bot/Commands/AskCommand.cs` | let a command ask the agent |

```csharp
public sealed class PartyTools(Talk talk, BotShelf shelf, PartySettings settings)
{
    [Tool]
    [Description("Writes down what the person you talk with brings to the party.")]
    public async Task<string> BringToParty([Description("What they bring, like a bag of crisps.")] string thing)
    {
        await shelf.AddAsync("party", $"{talk.Person.Name}: {thing}");
        return "It is on the list.";
    }
}
```

| Folder | What |
| --- | --- |
| `bot/` | your bot |
| `panel/` | the pages in the browser, all colours in `panel/src/theme.css` |
| `sdk/` | the engine. You never have to open it |
| `documents/` | how it all works, as an Obsidian vault. Begin at `documents/Home.md` |
| `data/` | what the bot keeps, made at the first start. Never in git, and worth a backup |
