import { api } from '~/api.ts'
import { drawIcons } from './mark.ts'

const STYLES = '/design.css'
const styles = () => document.querySelector<HTMLLinkElement>(`link[href^="${STYLES}"]`)

export function tellBrowser() {
  const colour = getComputedStyle(document.documentElement).getPropertyValue('--color-bg').trim()
  if (colour) document.querySelector('meta[name="theme-color"]')?.setAttribute('content', colour)
}

export function wearAgain(): Promise<void> {
  const now = styles()
  if (!now) return Promise.resolve()
  const next = now.cloneNode() as HTMLLinkElement
  next.href = `${STYLES}?${Date.now()}`
  return new Promise((done) => {
    const finish = () => {
      now.remove()
      tellBrowser()
      done()
    }
    next.addEventListener('load', finish)
    next.addEventListener('error', finish)
    now.after(next)
  })
}

export async function keepUpToDate() {
  const look = await api.look()
  if (!look.design || look.made === __DESIGN_KIT__) return drawIcons(look.icons)
  const [{ designFrom }, { keep }] = await Promise.all([import('@evil-ui/design'), import('./look.ts')])
  await keep(designFrom(look.design))
}
