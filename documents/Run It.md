---
tags: [how-to]
updated: 2026-12-26
---

# Run It

## On your own machine

```bash
./start.sh
```

It builds the panel when it changed, starts the bot and prints the link. **Done when** the panel says "Raven is on", with the name of your bot.

Without the script, on any system: `npm ci` and `npm run build` in `panel/`, then `dotnet run --project bot`.

## On a server

```bash
docker compose up -d
docker compose logs bot
```

The logs hold the link for the first start. Change `Site` in `compose.yml` to the address where you open the panel, so that the link is right.

> [!warning] Never put the panel on the internet without https
> It listens on this machine only. Let a tunnel or a proxy with https stand in front of it.

## What you can set

| Setting | What |
| --- | --- |
| `--Http` | where the panel listens, `http://127.0.0.1:8223` when left out |
| `--Data` | the folder for everything it keeps, `data` when left out |
| `--Site` | the address in the first link, when that is another one |

Each of them also works as an environment variable: `Http`, `Data`, `Site`. Everything else is in the panel.

A second bot is the same program with its own folder and address:

```bash
./start.sh --Data data-2 --Http http://127.0.0.1:8300
```

## A new version

Pull or change the code, then `./start.sh` or `docker compose up -d --build`. The panel tells whoever has it open that there is a new version. The data stays.

## Saving it

Copy the folder `data/`, or the volume `data` of the container. **Done when** a copy starts with `--Data` and knows your channels.

## Without Discord

`./scripts/pretend.sh` starts the bot together with a small pretend Discord. It prints the token to paste. Use it to work on the panel or the engine.

| Address | What |
| --- | --- |
| `POST /pretend/say?who=Mira&room=kitchen&text=hello&toTheBot=true` | somebody says something |
| `POST /pretend/press?who=Mira&room=kitchen&button=Yes, do it` | somebody presses a button |
| `GET /pretend/posts` | everything that was said |

## When it does not work

| You see | Do |
| --- | --- |
| "Discord does not let the bot read messages yet" | On the page of your bot at Discord, switch on "Message Content Intent". Then press "I switched it on", or connect again |
| "Your bot may not write here any more" | Give the bot "View Channel" and "Send Messages" in that channel |
| "This agent runs on the Claude plan of the owner" | A plan is for one person. Give the agent a model with a key, in the Hive |
| "Your bot runs already" | It runs in another window or as a service. Two at once would answer everything twice |
| You forgot the password of the panel | Take the line `password` out of `data/settings.json` and start the bot again. It prints a new link |
