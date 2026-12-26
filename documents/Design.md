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

1. The panel walks somebody through it the first time: a password, the token of the bot, the address and a key of the Hive, one channel.
2. Every channel has one agent and one way to speak:

| Way | It speaks when |
| --- | --- |
| Only when asked | somebody names it with @ or answers it |
| Always | anybody writes something |
| When it has something to add | also by itself, after a pause in the talk, and never twice in ten minutes |

3. **Listens along** hands the lines people say to each other to the Hive, so the agent knows what they talked about.
4. A careful agent asks "may I do this?" with two buttons. Only people with the role you chose can press them.
5. `/ask`, `/forget-me` and `/about` in Discord.
6. The panel can make a new agent in the Hive.
7. The practice room is a pretend channel in the panel. It runs the same code as Discord, so everything can be tried without a token.

## Layers in the SDK

| Project | Knows | Never knows |
| --- | --- | --- |
| `HiveBot.Core` | when to speak, what to say to the Hive, what comes back | Discord and the web |
| `HiveBot.DiscordNet` | Discord.Net | the panel |
| `HiveBot.Host` | the panel's addresses, sign-in, the practice room, the builder | how a decision is made |

Everything the bot remembers stands in small JSON files in `data/`. A bot has tens of channels and some hundred lines of diary, and files need no tools, no migrations and no server. Your own tools can put things on the same shelf.

## Taken over from Airy, as ideas

* Wait for a pause before joining in, sooner when a talk with the agent is going on.
* Never a ping to everybody, whatever an agent writes.
* Long answers are cut at a paragraph, never in a word.
* Discord numbers are texts in the browser, because they are too long for JavaScript.

## Not in here

Moderation, counting, levels and give-aways: that is Airy. Pictures in a message. More than one bot in one program: start it twice.
