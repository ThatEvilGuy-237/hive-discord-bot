---
tags: [how-to]
updated: 2026-12-26
---

# Make It Yours

Everything you change for your own bot stands in `bot/`. `bot/Program.cs` is the list of what it can do.

## A tool for your agents

A tool is a method. The agent calls it when it needs it, and the method runs on your machine.

1. Make a class in `bot/Tools/`.
2. Put `[Tool]` and a `[Description]` on every method that an agent may use. The agent only knows what stands in the description.
3. Add `builder.AddTools<YourTools>();` to `bot/Program.cs`.

```csharp
public sealed class DoorTools(Talk talk)
{
    [Tool(ReadsOnly = true)]
    [Description("Says whether the door of the clubhouse is open.")]
    public string IsTheDoorOpen()
    {
        return DateTime.Now.Hour >= 18 ? "It is open." : "It opens at six.";
    }
}
```

* `ReadsOnly = true` says that nothing changes. A careful agent asks for a yes before every other tool.
* `Talk` tells who speaks and where. Ask for it in the constructor when you need it.
* `BotShelf` keeps things under a name of your own: `AddAsync` and `ListAsync` for a list, `ReadAsync` and `WriteAsync` for one thing.
* Your own services work too: `builder.Services.AddSingleton<Weather>();`.
* `builder.AddTools<DoorTools>("old-raven");` gives the tool to one agent only.
* Throw `ToolFailedException` to tell the agent what did not work.

**Done when** the tool stands on the page Agents, under "What your own code adds", and an agent uses it in the practice room.

## A command

A command is a method too. Its parameters are what people fill in.

```csharp
public sealed class CoinCommand
{
    [Command("coin", "Flip a coin")]
    public string Flip()
    {
        return Random.Shared.Next(2) == 0 ? "Heads" : "Tails";
    }
}
```

* A parameter can be text, a number, yes or no, a `Person` or an enum. One with a default value may be left out.
* `OnlyForYou = true` shows the answer only to who asked. `CommandAnswer.OnlyForYou("...")` does it for one answer.
* `AgentDoor` lets a command ask the agent of the channel, like `/ask` does.
* `/about`, `/forget-me` and `/listen-again` are always there. People need them.

**Done when** you can type it in the practice room: `/coin`. Discord learns it at the next start.

## Its own words

What the bot itself says, like "May I do this?", can be in your language:

```csharp
builder.Words.MayIDoThis = "Mag ik dit doen?";
builder.Words.Yes = "Ja, doe maar";
builder.Words.No = "Nee";
```

All of them stand in `sdk/src/HiveBot.Core/BotWords.cs`. What an agent says comes from its instructions in the Hive.

## How patient it is

```csharp
builder.Manners.Pause = TimeSpan.FromSeconds(40);
builder.Manners.QuietAfterJoining = TimeSpan.FromMinutes(30);
```

[[When It Speaks]] says what each of them does.

## Its look

* Name and picture on Discord: in the panel, under Settings.
* A picture for each agent: on the page Agents. Switch on "Every agent speaks with its own name and picture" to show them on Discord.
* The panel itself: every colour stands in `panel/src/theme.css`, the mark in `panel/public/icons/icon.svg`.
