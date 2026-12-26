---
tags: [design]
updated: 2026-12-26
---

# Design

Asked for by the owner on 26 December 2026: no Discord connection inside [the Hive](https://thehive.thatevilguy.com), but a project of its own that shows how to build your own Discord bot on it. Airy is the example for what it can do, not for how it looks inside: "RE was quite old project, so it's not very well styled and easy to read as template. So maybe even built in an SDK type thing for it in a separate folder in same template."

## Two parts

| Folder | Who reads it | What |
| --- | --- | --- |
| `bot/` | everybody | Your bot: a start file, your tools, your commands |
| `sdk/` | nobody has to | The engine: Discord, when to speak, storage, the address the panel talks to |
| `panel/` | who wants another look | The web panel, all colours in `panel/src/theme.css` |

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
  desk --> voice[PlaceVoice: ask, answer, wait for a yes]
  voice --> hive[HiveLine]
  voice --> room[IRoom: Discord, practice, a command]
```

Every channel has one desk, and a desk does one thing at a time. So answers never cross each other, and nothing needs a lock.

## Settings that draw themselves

Asked for on 26 December 2026: "isn't it missing commands and stuff like that as in Airy?" Airy has properties with a label on each command, and a page that draws a field for each. That idea is here too, with four things done another way:

| In Airy | Here | Why |
| --- | --- | --- |
| Settings are properties of the command | A small class of its own | The command stays readable, and two tools can share one |
| A text says which field it is (`UiHint = "slider:1,25"`) | The type of the property says it | A typing mistake is found by the compiler |
| A table in the database, filled with every usual value | One file with only what somebody changed | A new usual value in the code reaches everybody who left it alone |
| Some settings need a restart | Every setting counts at once | One object holds them, and the panel writes into it |

The pauses and the words of the bot itself go the same way: `Manners` and `BotWords` are settings classes like yours.

A new kind of field is one class in `sdk/src/HiveBot.Core/Settings/Kinds/`, one line in `SettingMaker`, and one component in `panel/src/fields/`.

## Taken over from Airy, as ideas

* Wait for a pause before joining in, sooner when a talk with the agent is going on.
* Never a ping to everybody, whatever an agent writes.
* Long answers are cut at a paragraph, never in a word.
* Discord numbers are texts in the browser, because they are too long for JavaScript.

## Not in here

Moderation, counting, levels and give-aways: that is Airy. Pictures in a message. More than one bot in one program: start it twice, each with its own folder, see [[Run It]].
