# Hive Discord Bot

The start of your own Discord bot with AI agents in it. The bot is the mouth. The agents live in [the Hive](https://thehive.thatevilguy.com): they think there, and they remember there.

![The panel: what the bot said today, and where it talks](documents/pictures/panel.webp)

* **A panel in the browser** where you connect channels, make agents and see what the bot did.
* **Three ways to speak**: only when asked, always, or by itself when it has something to add.
* **Your own tools and commands** are ordinary C# methods.
* **Settings draw themselves**: put `[Setting("...")]` on a property, and the panel has a field for it.
* **Any look you like**: nine ready designs, or six choices of your own.
* **A practice room**, so you can try everything before anybody on Discord sees it.

## What you need

| | |
| --- | --- |
| .NET 10 and Node 22 or newer | or Docker, see [Run It](documents/Run%20It.md) |
| A place in the Hive | that is where the agents live. For now it is by invitation |
| A bot on Discord | free, and the panel takes you through it |

No place in the Hive or no bot yet? Press "Later" and look around. The practice room works without Discord.

## Start it

Make your own copy with **Use this template**, and then:

```bash
./start.sh
```

It prints a link. Open it, and the panel takes you through the rest: a password, the key of your Hive, your bot on Discord, its first channel.

The token of your bot and your key are typed there, never in a file. The bot seals them in `data/`, and that folder is never in git.

## Make it yours

`bot/` is your bot, and the only folder you have to read.

| Look at | To |
| --- | --- |
| `bot/Program.cs` | see everything that your bot can do, in one list |
| `bot/Tools/PartyTools.cs` | give your agents a tool of your own |
| `bot/Commands/RollCommand.cs` | make a command like `/roll` |
| `bot/Commands/RollSettings.cs` | give it settings that you change in the panel |
| `bot/Commands/AskCommand.cs` | let a command ask the agent |
| `bot/design.json`, `bot/mark.svg` | give the panel your colours, letters and mark |

```csharp
public sealed class PartyTools(Talk talk, BotStorage storage, PartySettings settings)
{
    [Tool]
    [Description("Writes down what the person you talk with brings to the party.")]
    public async Task<string> BringToParty([Description("What they bring, like a bag of crisps.")] string thing)
    {
        await storage.AddAsync("party", $"{talk.Person.Name}: {thing}");
        return "It is on the list.";
    }
}
```

[Make It Yours](documents/Make%20It%20Yours.md) goes through it step by step.

## Give it another look

![The same panel in nine designs](documents/pictures/designs.webp)

Choose one in the panel, under Settings, "Its look". Or make your own with six choices: dark or light, two colours, letters, corners and text size. The rest is worked out for you, so it can always be read. [Change The Look](documents/Change%20The%20Look.md) has more.

## What is where

| Folder | What |
| --- | --- |
| `bot/` | your bot |
| `panel/` | the pages in the browser |
| `sdk/` | the engine. You never have to open it |
| `documents/` | how it all works, as an Obsidian vault. Begin at [Home](documents/Home.md) |
| `data/` | what the bot keeps, made at the first start. Never in git, and worth a backup |

## Licence

[MIT](LICENSE), by Thatevilguy. Use it, change it, sell it. Only keep the licence with it.

Two things in here have their own terms:

* The two packages of the Hive in `sdk/packages`. You may use them and pass them on with your bot, unchanged.
* The letters in `panel/src/fonts`: Lexend and Space Grotesk, under the SIL Open Font License.
