import type { Remembers, SpeakWay } from './shapes.ts'

export interface WayWords {
  value: SpeakWay
  title: string
  short: string
  about: string
}

export const WAYS: WayWords[] = [
  { value: 'when-asked', title: 'Only when asked', short: 'When asked', about: 'Somebody names it with @ or answers it.' },
  { value: 'something-to-add', title: 'When it has something to add', short: 'By itself', about: 'It listens and joins in after a pause. Then it keeps quiet for a while.' },
  { value: 'always', title: 'Always', short: 'Always', about: 'It answers everything. Good for a channel of its own.' },
]

export const wayWords = (way: SpeakWay) => WAYS.find((known) => known.value === way)?.title ?? way

export const REMEMBERS: Record<Remembers, string> = {
  professional: 'Looks things up',
  personal: 'Remembers like a friend',
  story: 'Keeps a story going',
}

const MINUTE = 60_000
const HOUR = 60 * MINUTE
const DAY = 24 * HOUR
const clock = new Intl.DateTimeFormat('en-GB', { hour: '2-digit', minute: '2-digit' })
const date = new Intl.DateTimeFormat('en-GB', { day: 'numeric', month: 'short', hour: '2-digit', minute: '2-digit' })

const dayOf = (moment: number) => new Date(moment).toDateString()

export function whenWords(at: string, now = Date.now()): string {
  const moment = Date.parse(at)
  const ago = now - moment
  if (ago < MINUTE) return 'just now'
  if (ago < HOUR) return `${Math.floor(ago / MINUTE)} min ago`
  if (dayOf(moment) === dayOf(now)) return clock.format(moment)
  return dayOf(moment) === dayOf(now - DAY) ? `yesterday ${clock.format(moment)}` : date.format(moment)
}

export const counted = (number: number, one: string, many = `${one}s`) => `${number} ${number === 1 ? one : many}`

const FACES = 6

export function colourOf(name: string): string {
  let sum = 0
  for (const letter of name) sum = (sum * 31 + (letter.codePointAt(0) ?? 0)) % 9973
  return `var(--face-${(sum % FACES) + 1})`
}

export const initialOf = (name: string) => [...name.trim()][0]?.toUpperCase() ?? '?'
