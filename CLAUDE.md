# Hive Discord Bot

A template: the start of a Discord bot whose agents live in the Hive. Read `README.md`, then `documents/Design.md` and `documents/When It Speaks.md`.

- `bot/` is what a maker reads: a start file, tools, commands, the design and the mark. Keep it small enough for five minutes. What every bot needs goes into `sdk/`.
- Layers in `sdk/src`: `HiveBot.Core` knows neither Discord nor the web. `HiveBot.DiscordNet` is the only one that uses Discord.Net. `HiveBot.Host` has the panel's addresses, the practice room and the builder.
- C#: explicit types (no `var`, also in lambdas), constructor and then statements instead of object initializers, one type per file, controllers only, no code comments. The compiler checks most of it (`.editorconfig`).
- Somebody reads this on a phone. So:
  - One thing per line. No choice inside a choice, no looking up and throwing on one line, no line over 150 signs.
  - A fixed set of words is an enum, never loose texts: `TextFile`, `Mark`, and in the panel a union type. Use what .NET has, like `MediaTypeNames`.
  - A number or a text has one home and a name that says what it limits. The limits of Discord stand in `DiscordLimits`.
  - A class has one job and asks for at most six others. A method fits on a screen.
  - Say what a thing is: `(ToolInfo tool) => tool.Name`, never `one` or `x`. A class is named after its job in words a programmer knows (store, registry, handler), never after a picture (shelf, desk, ears).
  - An id has its own type (`AgentId`, `PlaceId`). It is text only at the edge: Discord, the Hive, an address of the panel.
  - Before you write a small helper, look for it: `Shorten`, `Fill`, `ToSentence` and `ToWord` are there.
- A setting is a property with `[Setting]` on a class that a command, a tool or `AddSettings` asks for. Its type chooses the field. The object is one for the whole bot and changes while the bot runs, so read it when you need it and never copy it at the start.
- Texts for a model stand in `sdk/src/HiveBot.Core/Texts/*.md`. What the bot itself says stands in `BotWords`.
- The panel: Vue, no component kit. No colour or corner of its own in a component, only the names of the design (`documents/Change The Look.md`). Fill with `--color-accent`, write with `--color-accent-text`. Look at a change in a dark and a light design. Fields and buttons are 48 px, and one colour is the one thing to press.
- Secrets (the token of the bot, the key of the Hive) are sealed in `data/`. They never go into a log, an answer of the panel or git.
- `InvariantGlobalization` needs `PredefinedCulturesOnly=false` beside it: Discord.Net makes a culture for every server and loads none of them otherwise.
- Tests: `dotnet test HiveDiscordBot.slnx`, and in `panel/`: `npm test` and `npm run check`. No test asks a real model or needs a real token. `sdk/tests/PretendDiscord` is a small Discord of our own, `scripts/pretend.sh` starts the bot on it.
- The two packages of the Hive stand in `sdk/packages` and the design kit in `panel/vendor`, so a clone builds anywhere.
- Exact package versions only. Short commit subjects.
