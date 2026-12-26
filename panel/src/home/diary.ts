import type { IconName } from '../parts/icons.ts'
import type { DiaryEntry, DiaryKind } from '../shapes.ts'
import { counted } from '../words.ts'

export interface DiaryLine {
  entry: DiaryEntry
  times: number
}

export const LOOKS: Record<DiaryKind, { icon: IconName; tone: 'accent' | 'ok' | 'danger' | 'still' }> = {
  answered: { icon: 'bubble', tone: 'accent' },
  'joined-in': { icon: 'spark', tone: 'accent' },
  'said-nothing': { icon: 'quiet', tone: 'still' },
  'asked-first': { icon: 'question', tone: 'accent' },
  'got-a-reply': { icon: 'check', tone: 'ok' },
  'went-wrong': { icon: 'warning', tone: 'danger' },
  connected: { icon: 'bolt', tone: 'ok' },
  away: { icon: 'bolt', tone: 'still' },
}

export function gather(entries: DiaryEntry[]): DiaryLine[] {
  const lines: DiaryLine[] = []
  for (const entry of entries) {
    const last = lines.at(-1)
    if (last && entry.kind === 'said-nothing' && last.entry.kind === 'said-nothing' && last.entry.place === entry.place) last.times += 1
    else lines.push({ entry, times: entry.times })
  }
  return lines
}

export function headOf({ entry, times }: DiaryLine): string {
  const agent = entry.agent ?? 'The bot'
  const often = times > 1 ? `, ${counted(times, 'time')}` : ''
  switch (entry.kind) {
    case 'answered':
      return entry.person ? `${agent} answered ${entry.person}` : `${agent} answered`
    case 'joined-in':
      return `${agent} joined in`
    case 'said-nothing':
      return `${agent} listened and had nothing to add${often}`
    case 'asked-first':
      return entry.person ? `${agent} asks ${entry.person} first` : `${agent} asks first`
    case 'got-a-reply':
      return `${agent} got a reply`
    case 'connected':
      return `${entry.text} is on Discord${often}`
    case 'away':
      return `Discord was away${often}`
    default:
      return `Something went wrong${often}`
  }
}

export const saysMore = (entry: DiaryEntry) => entry.kind !== 'connected' && entry.text.length > 0
export const isSpeech = (entry: DiaryEntry) => ['answered', 'joined-in', 'asked-first'].includes(entry.kind)
