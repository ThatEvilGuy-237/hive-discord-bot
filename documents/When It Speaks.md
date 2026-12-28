---
tags: [behaviour]
updated: 2026-12-26
---

# When It Speaks

Every channel has one agent and one way to speak.

| Way | It speaks when |
| --- | --- |
| **Only when asked** | somebody names the bot with @, or answers one of its messages |
| **Always** | anybody writes something. Several messages in a row get one answer |
| **When it has something to add** | it is asked, and also by itself after a pause in the talk |

A private message is always an answer away, when you switched private messages on.

## Joining in by itself

1. People talk, and it listens.
2. It waits for a pause of 20 seconds. When nobody pauses, it looks after 8 messages or a minute.
3. The agent reads what was said and decides: say something, or leave it. When it leaves it, nobody sees that.
4. After it joined in, it keeps quiet for 10 minutes. After it had nothing to add, it looks again after 3 minutes at the earliest.

Whoever it just spoke with is still in a talk with it for 3 minutes. Then a pause of 6 seconds is enough, so nobody has to type @ again.

What the agent reads at that moment stands in `sdk/src/HiveBot.Core/Texts/something-to-add.md` and `still-in-talk.md`. We tried it on 23 made-up moments with the real Hive: a wrong city in a quiz, bleach with vinegar, "see you at six", two people who make up. A small, cheap model was right 23 times. A bigger one was right 22 times: it said goodbye once when nobody needed it. So the smallest model is good enough for a channel.

Every look is a question to the agent, so it costs a little. In a channel where people talk all day that is about 20 small questions an hour.

## Calling somebody

When the agent writes @ and a name, that person gets a ping, like from anybody else. The bot knows the names of who spoke or was named since it started, and asks Discord for the others on the server.

* At most five people hear one answer.
* `@everyone`, `@here` and roles never work, whatever the agent writes.
* When it knows two people with that name, nobody gets a ping.

## The numbers

You change them in the panel, under Settings, "How patient it is". In code they stand on `builder.Timing`.

| Name | Now | What |
| --- | --- | --- |
| `Pause` | 20 seconds | the silence before it thinks about joining in |
| `ShortPause` | 6 seconds | the same, for who it just spoke with |
| `LongestPause` | 1 minute | after this it looks, also without a pause |
| `MessagesWithoutPause` | 8 | after this many messages too |
| `StillInTalk` | 3 minutes | how long somebody is still in a talk with it |
| `QuietAfterJoining` | 10 minutes | the rest after it joined in |
| `QuietAfterNothing` | 3 minutes | the rest after it had nothing to add |
| `WaitForAnAnswer` | 10 minutes | how long its own question stays open |

In the practice room the pauses are shorter, so you do not have to wait.

## Asking for a yes

A careful agent asks before it changes something. The bot shows the question with two buttons. Rather no buttons? Switch off "Ask for a yes first" under Settings, and the agent decides by itself. That counts for the tools in `bot/Tools`. A tool that the agent has from the Hive still asks, until you switch off Careful at the agent there.

With the buttons you choose under Settings who may press them: who asked for it, everybody, or one role. Whoever may manage the server always can.

While a question is open, the agent does nothing else in that channel. Somebody who asks something hears that it is their turn next, and it is. When nobody answers within ten minutes, the agent leaves it.

An answer that somebody gives in the Hive counts too. A question also survives a restart of the bot.

## When something is wrong

Whoever asked hears "I cannot think right now. Try again in a moment." Nobody else hears anything. The real reason stands on Home, under "What happened".
