import { designFrom, isSameDesign, MADE_BY, tokensOf, type Design } from '@evil-ui/design'
import usual from '../../../bot/design.json'
import { api } from '../api.ts'
import type { LookView } from '../shapes.ts'
import { drawIcons } from './mark.ts'
import { tellBrowser, wearAgain } from './wear.ts'

export const USUAL = designFrom(usual)

export function tryOn(design: Design) {
  const { style } = document.documentElement
  style.setProperty('color-scheme', design.mode)
  for (const [name, value] of Object.entries(tokensOf(design))) style.setProperty(name, value)
  tellBrowser()
}

export function takeOff() {
  document.documentElement.removeAttribute('style')
  tellBrowser()
}

export async function keep(design: Design): Promise<LookView> {
  const look = isSameDesign(design, USUAL) ? await api.removeLook() : await api.saveLook({ design, made: MADE_BY, tokens: tokensOf(design) })
  await wearAgain()
  takeOff()
  await drawIcons(look.icons).catch(() => undefined)
  return look
}
