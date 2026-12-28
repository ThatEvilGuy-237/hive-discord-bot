---
tags: [privacy]
updated: 2026-12-26
---

# Who Hears What

What people write to an agent goes to your Hive, and from there to the AI model of that agent. Tell the people on your server. `/about` tells it to everybody who asks, in every channel.

## What leaves Discord

| What | When |
| --- | --- |
| a message to the agent | always, that is what it is for |
| what people say to each other | only in a channel where it listens along |
| a private message | only when you switched private messages on |
| pictures and files | never. The agent hears that there was one, and its name |
| messages of other bots | never |

With each message go the number of the person on Discord and the name that they have on that server.

## What stays where it was said

An agent that knows the people remembers what it hears. Some of that must not travel.

* **Another server** never hears it.
* **A closed channel** keeps to itself: what is said in a channel that not everybody can see never comes back in another one. The other way round too, so in a closed channel the agent only knows what was said there.
* **A private message** only comes back to the same person, in private. A harmless remark about somebody else may reach that other person, on a server where both are.

A public thread belongs to its channel, a private thread to itself.

## Being left alone

* `/forget-me`: every agent of this bot forgets the person. From then on the bot only hears them when they talk to it.
* `/listen-again` turns that around.

## What the bot keeps

It stands in the folder `data/`, which only the user of the bot can open.

| File | What |
| --- | --- |
| `settings.json` | the password (only a hash), the token and the key (sealed), your choices |
| `channels.json` | which agent talks where |
| `commands.json`, `tools-off.json` | which commands and tools are on, who may use them and where |
| `own-settings.json` | the settings of your commands and tools, only what somebody changed. Keys are sealed |
| `diary.json` | the last 1,000 things that happened, with the first 300 characters of an answer. Of a private message it only keeps that there was one |
| `questions.json` | questions that wait for a yes |
| `left-out.json` | the numbers of who wants to be left alone |
| `pictures/` | the pictures of your agents |
| `look.json`, `app-icons.json`, `app-icons/` | the design that somebody chose for the panel, and the icons drawn from it |
| `own/` | what your own tools keep |
| `keys/` | what the seal is made with. Without it the token and the key have to be typed again |

The names of who spoke are only in its memory, so an agent can call somebody. After a restart they are gone.

The talks themselves stand in the Hive.
