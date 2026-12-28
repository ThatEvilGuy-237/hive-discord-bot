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
public sealed class DoorTools
{
    [Tool(ReadsOnly = true)]
    [Description("Says whether the door of the clubhouse is open.")]
    public string IsTheDoorOpen()
    {
        return DateTime.Now.Hour >= 18 ? "It is open." : "It opens at six.";
    }
}
```

* `ReadsOnly = true` says that nothing changes. A careful agent asks for a yes before every other tool, unless "Ask for a yes first" is off under Settings.
* `Talk` tells who speaks and where. Ask for it in the constructor when you need it.
* `BotStorage` keeps things under a name of your own: `AddAsync` and `ListAsync` for a list, `ReadAsync` and `WriteAsync` for one thing.
* Your own services work too: `builder.Services.AddSingleton<Weather>();`.
* `builder.AddTools<DoorTools>("old-raven");` gives the tool to one agent only.
* Throw `ToolFailedException` to tell the agent what did not work.

**Done when** the tool stands on the page Commands, under "What your agents can do", and an agent uses it in the practice room.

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
* `Who = WhoMayUse.Caretakers` is for a command that not everybody may use, like taking messages away. The panel can change it.
* `AgentClient` lets a command ask the agent of the channel, like `/ask` does.
* `/about`, `/forget-me` and `/listen-again` are always there. People need them.

On the page Commands you switch your own ones on or off, and choose who may use them and where. Discord hears about it at once.

**Done when** you can type it in the practice room: `/coin`. Discord learns a new one at the next start.

## A setting

What may change without new code is a setting. Make a class with `[Setting]` on its properties, and ask for it in the constructor of your command or tool:

```csharp
public sealed class CoinSettings
{
    [Setting("What it says for heads")]
    public string Heads { get; set; } = "Heads. {name} wins!";

    [Setting("How often one person may flip in a minute")]
    [Range(1, 60)]
    public int Most { get; set; } = 10;
}

public sealed class CoinCommand(Talk talk, CoinSettings settings)
```

That is all. The panel draws the fields on the page Commands, a change counts at once, and it is still there after a restart. The value in your code is the usual one. The bot only keeps what somebody changed, so a new usual value in your code reaches everybody who left it alone.

| The property is a | In the panel |
| --- | --- |
| `bool` | a switch |
| `int`, `double` | a number. `[Range(1, 60)]` says from where to where |
| `string` | a text. `Lines = 5` makes room for a longer one. A mark like `{name}` in your usual text becomes a button that puts it in |
| `string` with `Secret = true` | a key or a password. It is sealed, and the panel never shows it again |
| `TimeSpan` | a time, in seconds, minutes, hours or days |
| an enum | a choice. `[Description("...")]` gives an answer other words |
| `List<string>` | a list |
| `Place?`, `Role?`, `Agent?` | a channel, a role, one of your agents. `List<Place>` and `List<Role>` take more than one |

* You do not have to register the class. The bot finds it because your command or tool asks for it.
* A mark like `{name}` gets its value in your code: `settings.Heads.Fill("name", talk.Person.Name)`.
* The second text is the small line under a field: `[Setting("Tip", "Leave it empty for no tip.")]`.
* `Group = "Money"` puts fields together under a title.
* `[Required]` and `[MaxLength(40)]` count too. A number or a time with a `?` may stay empty.
* Settings for the whole bot: `builder.AddSettings<ClubSettings>("The clubhouse");`. They stand on the page Settings, and every command, tool and service can ask for them.

**Done when** you change it in the panel, press "Save and try it", and the practice room does it the new way.

## Its own words

What the bot itself says, like "May I do this?", can be in your language. In the panel: Settings, "What the bot itself says". Or in your code, so that every copy of your bot begins with it:

```csharp
builder.Words.MayIDoThis = "Mag ik dit doen?";
builder.Words.Yes = "Ja, doe maar";
builder.Words.No = "Nee";
```

What an agent says comes from its instructions in the Hive.

## How patient it is

In the panel: Settings, "How patient it is". Or in your code:

```csharp
builder.Timing.Pause = TimeSpan.FromSeconds(40);
builder.Timing.QuietAfterJoining = TimeSpan.FromMinutes(30);
```

[[When It Speaks]] says what each of them does.

## Its look

* Name and picture on Discord: in the panel, under Settings.
* A picture for each agent: on the page Agents. Switch on "Every agent speaks with its own name and picture" to show them on Discord.
* The panel itself: choose a design under Settings, "Its look", or put it in `bot/design.json`. The mark is `bot/mark.svg`. See [[Change The Look]].
