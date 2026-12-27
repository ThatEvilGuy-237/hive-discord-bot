import { DESIGNS, designFrom, FONTS, isSameDesign, stackOf, tokensOf, type Design } from '@evil-ui/design'

export const titleOf = (design: Design) => DESIGNS.find((known) => isSameDesign(designFrom(known), design))?.title ?? 'Your own'

const plainName = (stack: string) => stack.split(',')[0]!.replaceAll(/["']/g, '').trim()

export function fontChoices(now: string) {
  const known = FONTS.map((font) => ({ value: font.name, title: font.name, font: font.stack }))
  return known.some((font) => font.value === now) ? known : [...known, { value: now, title: plainName(now), font: stackOf(now) }]
}

export interface Moved {
  cards?: string
  words?: string
}

export function movedIn(design: Design): Moved {
  const tokens = tokensOf(design)
  const way = design.mode === 'dark' ? ['darker', 'lighter'] : ['lighter', 'darker']
  return {
    cards: tokens['--color-surface'] === design.surface ? undefined : `The cards are a bit ${way[0]} than this, so that you can read what stands on them.`,
    words: tokens['--color-accent-text'] === design.accent ? undefined : `Buttons have exactly this colour. Words and icons in it are a bit ${way[1]}, so that you can read them.`,
  }
}

export const fileOf = (design: Design) => `${JSON.stringify(design, null, 2)}\n`
