---
tags: [how-to, design]
updated: 2026-12-26
---

# Change The Look

The panel can wear any design. You choose six things, and the design kit works out all the other colours and sizes, so that everything can still be read.

![Nine ready designs](pictures/designs.webp)

## In the panel

Settings, "Its look", **Change the look**. Choose a ready design or make your own. The page wears it at once, and nobody else sees it before you press Save. Then everybody who opens the panel gets it, on the sign-in page and on the home screen of a phone too.

**Done when** the panel in another browser changes without a reload.

## For every copy of your bot

`bot/design.json` is the look that a new bot begins with. "Copy it" on the same page gives you the text for it:

```json
{
  "mode": "dark",
  "accent": "#ffb53e",
  "surface": "#261e3b",
  "font": "Lexend",
  "corners": 16,
  "text": 1
}
```

| Choice | What |
| --- | --- |
| `mode` | `dark` or `light` |
| `accent` | the colour to press |
| `surface` | the colour of the cards. The page, the lines and the texts follow it |
| `font` | `Lexend`, `Space Grotesk`, `System`, `System serif`, `System mono`, or one of your own |
| `corners` | from 0, square, to 28, round |
| `text` | from 0.9, small, to 1.3, big |

Then run `./start.sh` again. **Done when** a bot with an empty data folder has the new look.

> [!note] What somebody saved in the panel goes before the file
> "Back to the first look" and Save brings the file back.

## Its mark

`bot/mark.svg` is the picture at the top of the panel, in the tab of the browser and on the home screen of a phone. Put your own in its place. A colour of the design is written like this, and then the mark changes along:

```xml
<path fill="var(--color-accent, #ffb53e)" d="..."/>
```

The second colour is for programs that do not know the design. The icons for a phone are drawn from the mark when you open the panel. Do you have finished pictures? Put them in `panel/public/icons/`, and they are used instead: `icon-192.png`, `icon-512.png`, `maskable-512.png` with room around it, and `apple-touch-icon.png` of 180 pixels.

## Letters of your own

1. Put the font file in `panel/src/fonts/`, and an `@font-face` for it in `fonts.css` there.
2. Write its name in `bot/design.json`, with a spare one behind it: `"font": "'Comic Neue', cursive"`.

## Change more than that

Every part of the panel paints with names, never with a colour of its own:

| Name | For |
| --- | --- |
| `--color-bg`, `--color-surface`, `--color-surface-hi`, `--color-surface-mute` | the page, a card, something raised on a card, a field |
| `--color-border`, `--color-border-hi` | a line, a stronger line |
| `--color-fg`, `--color-text-dim`, `--color-muted` | text, less important, least important |
| `--color-accent`, `--color-on-accent` | a filled button and the text on it |
| `--color-accent-text` | words, icons and lines in the colour to press |
| `--color-ok`, `--color-danger` | good, wrong |
| `--r-1` to `--r-4`, `--r-pill` | corners: a chip, a button, a row, a card, a pill |

Build a new page with these names, and it fits every design at once. A few things that only this panel has, like the bubbles and the colours behind the faces, stand in `panel/src/theme.css`.

The kit is `@evil-ui/design`, a small package without other packages in it. It travels along in `panel/vendor/`, with its own readme inside.
