---
tags: [design]
updated: 2026-12-26
---

# Design

[The Hive](https://thehive.thatevilguy.com) knows nothing about Discord. A bot needs its own token, its own rights on a server and its own manners for when to speak, so it is a project of its own. This one is the start for yours: small enough to read, with the hard part put away.

## Two parts

| Folder | Who reads it | What |
| --- | --- | --- |
| `bot/` | everybody | Your bot: a start file, your tools, your commands |
| `sdk/` | nobody has to | The engine: Discord, when to speak, storage, the address the panel talks to |
| `panel/` | who wants other pages | The web panel. Its colours come from `bot/design.json`, see [[Change The Look]] |

```csharp
HiveBotBuilder builder = HiveBotBuilder.Create(args);
builder.AddTools<PartyTools>();
builder.AddCommands<AskCommand>();
await builder.Build().RunAsync();
```

## What it does

1. The panel walks somebody through it the first time: a password, the address and a key of the Hive, the token of the bot, one channel.
2. Every channel has one agent and one way to speak. See [[When It Speaks]].
3. A careful agent asks "may I do this?" with two buttons.
4. `/about`, `/forget-me` and `/listen-again` are always there. `/ask` and `/roll` stand in `bot/` as examples.
5. The panel can make a new agent in the Hive. The Hive got `POST /v1/agents` for it.
6. The practice room is a pretend channel in the panel. It runs the same code as Discord, so everything can be tried without a token.
7. Each agent can speak with its own name and picture, through a webhook of the channel.
8. Every command and tool has a switch, a rule for who may use it and where, and settings that the panel draws by itself.

## Layers in the SDK

| Project | Knows | Never knows |
| --- | --- | --- |
| `HiveBot.Core` | when to speak, what to say to the Hive, what comes back | Discord and the web |
| `HiveBot.DiscordNet` | Discord.Net | the panel |
| `HiveBot.Host` | the panel's addresses, sign-in, the practice room, the builder | how a decision is made |

Everything the bot remembers stands in small JSON files in `data/`. A bot has tens of channels and some hundred lines of diary, and files need no tools, no migrations and no server. Your own tools can put things on the same shelf.

## How a message goes

```mermaid
flowchart LR
  ears[Ears] --> listener[Listener]
  practice[Practice room] --> listener
  listener --> desk[PlaceDesk: whose turn is it]
  desk --> voice[PlaceVoice: ask the agent, say the answer]
  desk --> matter[PlaceMatter: wait for a yes]
  voice --> hive[HiveLine]
  matter --> hive
  voice --> room[IRoom: Discord, practice, a command]
  matter --> room
```

Every channel has one desk, and a desk does one thing at a time. So answers never cross each other, and nothing needs a lock.

## Settings that draw themselves

A maker writes a property, and the panel has a field for it. Four choices behind that:

| Choice | Not | Why |
| --- | --- | --- |
| A small class of its own | properties on the command | The command stays readable, and two tools can share one |
| The type of the property says which field it is | a text like `"slider:1,25"` | A typing mistake is found by the compiler |
| One file with only what somebody changed | a table with every usual value | A new usual value in the code reaches everybody who left it alone |
| Every setting counts at once | a restart | One object holds them, and the panel writes into it |

The pauses and the words of the bot itself go the same way: `Manners` and `BotWords` are settings classes like yours.

A new kind of field is one class in `sdk/src/HiveBot.Core/Settings/Kinds/`, one line in `SettingMaker`, and one component in `panel/src/fields/`.

## The look is six choices

Everybody wants other colours, and most hand-picked colours cannot be read. So a design here is six choices, and a small kit works out the other sixty values and moves a colour until its text can be read. The panel only knows their names. The bot keeps the values that the browser worked out, and gives them to everybody as `/design.css`, before somebody signs in too. It only takes colours, sizes and fonts, so nothing else can travel in a look.

## Small things that matter

* It waits for a pause before it joins in, and less long when a talk with the agent is going on.
* Never a ping to everybody, whatever an agent writes.
* Long answers are cut at a paragraph, never in a word.
* Discord numbers are texts in the browser, because they are too long for JavaScript.

## Not in here

Moderation, counting, levels and give-aways. Pictures in a message. More than one bot in one program: start it twice, each with its own folder, see [[Run It]].
