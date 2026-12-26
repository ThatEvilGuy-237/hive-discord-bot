---
tags: [home, map]
aliases: [Start here, Index]
updated: 2026-12-26
---

# Hive Discord Bot

The start of your own Discord bot. The bot is the mouth. The agents live in [the Hive](https://thehive.thatevilguy.com): they think there, and they remember there.

> [!tip] New here?
> Start it with `./start.sh` and open the link that it prints. Then read [[Make It Yours]].

## Map

| You want to | Read |
| --- | --- |
| add a tool, a command or your own words | [[Make It Yours]] |
| give it other colours, letters or your own mark | [[Change The Look]] |
| know when an agent speaks, and when it keeps quiet | [[When It Speaks]] |
| know who hears what, and what is kept | [[Who Hears What]] |
| put it on a server, update it, save it | [[Run It]] |
| see why it is built this way | [[Design]] |
| change the pages in the browser | [[Panel]] |

## In one picture

```mermaid
flowchart LR
  discord[Discord] -->|messages, buttons, commands| bot[Your bot]
  panel[The panel] -->|channels, agents, practice| bot
  bot -->|asks an agent, hands over what it heard| hive[The Hive]
  hive -->|calls your tools, asks for a yes| bot
```
