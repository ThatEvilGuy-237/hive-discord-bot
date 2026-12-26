---
tags: [design, panel]
updated: 2026-12-26
---

# The Panel

The pages in the browser where you connect agents, make agents and see what the bot did.

## The idea

A bot lives in speech bubbles, so the panel is made of them. What was said stands in a bubble. The three ways to speak are three small drawn chats, so nobody has to read what they mean. The mark is a `#` in a bubble: a channel that talks.

The first look is family of the Hive (dark plum, honey for the one thing to press) with a shape of its own: round and chunky, and the font Lexend, which is made to be easy to read. No honeycomb. It is one of nine, and everybody can make a tenth: [[Change The Look]]. So no part of the panel has a colour of its own. It paints with names, and `bot/design.json` says what they are.

## The brief

| Slot | Decision | Rules |
| --- | --- | --- |
| Surface | A tool for one person, used on the phone as often as on a desk. So the sizes of a phone app and no mono type | S19, S20 |
| Usual case | Look whether it is on and what it said, then put it away | S21 |
| Exception paths | First start, another channel, a new agent, something broken | S21, S22 |
| Blocks on Home | State in one sentence; what is wrong, only when something is; three numbers; where it talks; what happened | S5, S6 |
| Frequent actions | "Add a channel" and "Make an agent" are buttons on their pages. One navigation: a bar with five places at the thumb on a phone, at the side on a desk. Settings are rare, so on a phone they are one button on Home | S15, S16 |
| States | Every list has a first-time text with one button, a waiting state, a line for trouble. Long names are cut, a hundred channels scroll | |
| Feedback | A choice fills at once, a button shows that it works, a saved thing says so, removing asks first | S12 |
| Progress | The first start has a bar with one part for each step. A step that is done already is not shown | S18, S22 |
| Text | One question for each step, no paragraphs of rules, and a kind line where people are afraid: the token, the key, listening along | S9 |
| Sizes and colour | Fields and buttons 48 px, text 16 px. One colour is the one thing to press, honey at first. Mint is good, rose is trouble | S20, S11, S13 |
| Platform | `dialog` for every sheet, `switch` as a checkbox with the role, `forms` and `autofill-sign-in-form`, `ime-safe-enter-submit` and `form-fields-automatically-fit-contents` for the chat field. The fields of a command use the checks of the browser itself (`min`, `max`, `required`), radios up to five answers and a `select` above that | |

## The pages

| Page | What |
| --- | --- |
| Home | is it on, what went wrong, where it talks, what happened |
| Channels | each channel with its agent and its way to speak |
| Commands | every command and tool of your own code: a switch, its fields, its settings, who may use it and where |
| Agents | your agents of the Hive, make one, give it a picture |
| Practice | a pretend channel with three people, to try everything without Discord |
| Settings | Discord, the Hive, who may say yes, how patient the bot is, what it says itself, the look, the password. On a phone it is the round button on Home |
| Its look | nine ready designs or your own, live on the page. From Settings |
| Start | the first time: a password, the Hive, Discord, one channel |
