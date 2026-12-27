import type { ChoiceGroup } from '~/parts/picks.ts'
import type { AvailableChoices, Draft, Field, FieldValue, Picked } from '~/shapes.ts'
import { counted } from '../words.ts'

type Kept = Field['value']

const isPick = (value: unknown): value is Picked => typeof value === 'object' && value !== null && 'id' in value
const same = (one: FieldValue, other: FieldValue) => JSON.stringify(one) === JSON.stringify(other)

export function plainOf(value: Kept): FieldValue {
  if (Array.isArray(value)) return value.map((one) => (isPick(one) ? one.id : one))
  return isPick(value) ? value.id : value
}

export const draftOf = (fields: Field[]): Draft => Object.fromEntries(fields.map((one) => [one.name, plainOf(one.value)]))

export function changesOf(fields: Field[], draft: Draft): Draft {
  return Object.fromEntries(fields.filter((one) => !same(plainOf(one.value), draft[one.name] ?? null)).map((one) => [one.name, draft[one.name] ?? null]))
}

export interface FieldSection {
  title: string
  fields: Field[]
}

export function sectionsOf(fields: Field[]): FieldSection[] {
  return [...new Set(fields.map((one) => one.group ?? ''))].map((title) => ({ title, fields: fields.filter((one) => (one.group ?? '') === title) }))
}

export const UNITS = [
  { name: 'second', seconds: 1 },
  { name: 'minute', seconds: 60 },
  { name: 'hour', seconds: 3600 },
  { name: 'day', seconds: 86_400 },
] as const

export type UnitName = (typeof UNITS)[number]['name']

export const secondsIn = (unit: UnitName) => UNITS.find((one) => one.name === unit)!.seconds

export function unitOf(seconds: number): UnitName {
  return UNITS.findLast((one) => seconds >= one.seconds && seconds % one.seconds === 0)?.name ?? 'second'
}

export function timeWords(seconds: number): string {
  const unit = unitOf(seconds)
  return counted(seconds / secondsIn(unit), unit)
}

export const changedIn = (fields: Field[]) => fields.filter((one) => !same(plainOf(one.value), plainOf(one.usual))).length

export function backWords(field: Field, now: FieldValue): string | null {
  const usual = plainOf(field.usual)
  if (same(usual, now)) return null
  if (typeof usual === 'number') return `Back to ${field.kind === 'time' ? timeWords(usual) : usual}`
  return field.kind === 'text' || field.kind === 'list' ? `Back to the first ${field.kind}` : null
}

interface Limits {
  kind: Field['kind']
  least?: number
  most?: number
}

export function rangeWords(field: Limits): string | undefined {
  if (field.least === undefined || field.most === undefined) return undefined
  return field.kind === 'time' ? `From ${timeWords(field.least)} to ${timeWords(field.most)}` : `From ${field.least} to ${field.most}`
}

const keptPicks = (value: Kept): Picked[] => (Array.isArray(value) ? value.filter(isPick) : isPick(value) ? [value] : [])

function groupsIn(kind: Field['kind'], available: AvailableChoices): ChoiceGroup[] {
  if (kind === 'agent') return [{ title: '', choices: available.agents.map((one) => ({ id: one.name, label: one.displayName })) }]
  if (kind === 'role') return available.servers.map((server) => ({ title: server.name, choices: server.roles.map((one) => ({ id: one.id, label: one.name })) }))
  return available.servers.flatMap((server) =>
    [...new Set(server.channels.map((one) => one.group ?? ''))].map((group) => ({
      title: [server.name, group].filter(Boolean).join(' · '),
      choices: server.channels.filter((one) => (one.group ?? '') === group).map((one) => ({ id: one.id, label: `#${one.name}` })),
    })),
  )
}

export function picksOf(kind: Field['kind'], value: Kept, available: AvailableChoices): ChoiceGroup[] {
  const groups = groupsIn(kind, available).filter((one) => one.choices.length > 0)
  const known = new Set(groups.flatMap((group) => group.choices.map((one) => one.id)))
  const gone = keptPicks(value).filter((one) => !known.has(one.id))
  const sign = kind === 'channel' ? '#' : ''
  return gone.length === 0 ? groups : [...groups, { title: 'Not there any more', choices: gone.map((one) => ({ id: one.id, label: `${sign}${one.name} (gone)` })) }]
}
