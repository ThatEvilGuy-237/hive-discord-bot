import type { ChoiceGroup } from '~/parts/picks.ts'
import type { AvailableChoices, Draft, Field, FieldValue, Picked, PickKind } from '~/shapes.ts'
import { counted } from '../words.ts'

type Kept = Field['value']

const isPick = (value: unknown): value is Picked => typeof value === 'object' && value !== null && 'id' in value
const same = (one: FieldValue, other: FieldValue) => JSON.stringify(one) === JSON.stringify(other)

export function plainOf(value: Kept): FieldValue {
  if (Array.isArray(value)) return value.map((item) => (isPick(item) ? item.id : item))
  return isPick(value) ? value.id : value
}

export const draftOf = (fields: Field[]): Draft => Object.fromEntries(fields.map((field) => [field.name, plainOf(field.value)]))

export function changesOf(fields: Field[], draft: Draft): Draft {
  return Object.fromEntries(fields.filter((field) => !same(plainOf(field.value), draft[field.name] ?? null)).map((field) => [field.name, draft[field.name] ?? null]))
}

export interface FieldSection {
  title: string
  fields: Field[]
}

export function sectionsOf(fields: Field[]): FieldSection[] {
  return [...new Set(fields.map((field) => field.group ?? ''))].map((title) => ({ title, fields: fields.filter((field) => (field.group ?? '') === title) }))
}

export const UNITS = [
  { name: 'second', seconds: 1 },
  { name: 'minute', seconds: 60 },
  { name: 'hour', seconds: 3600 },
  { name: 'day', seconds: 86_400 },
] as const

export type UnitName = (typeof UNITS)[number]['name']

export const secondsIn = (unit: UnitName) => UNITS.find((known) => known.name === unit)!.seconds

export function unitOf(seconds: number): UnitName {
  return UNITS.findLast((unit) => seconds >= unit.seconds && seconds % unit.seconds === 0)?.name ?? 'second'
}

export function timeWords(seconds: number): string {
  const unit = unitOf(seconds)
  return counted(seconds / secondsIn(unit), unit)
}

export const changedIn = (fields: Field[]) => fields.filter((field) => !same(plainOf(field.value), plainOf(field.usual))).length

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

function groupsIn(kind: PickKind, available: AvailableChoices): ChoiceGroup[] {
  if (kind === 'agent') return [{ title: '', choices: available.agents.map((agent) => ({ id: agent.name, label: agent.displayName })) }]
  if (kind === 'role') return available.servers.map((server) => ({ title: server.name, choices: server.roles.map((role) => ({ id: role.id, label: role.name })) }))
  return available.servers.flatMap((server) =>
    [...new Set(server.channels.map((channel) => channel.group ?? ''))].map((group) => ({
      title: [server.name, group].filter(Boolean).join(' · '),
      choices: server.channels.filter((channel) => (channel.group ?? '') === group).map((channel) => ({ id: channel.id, label: `#${channel.name}` })),
    })),
  )
}

export const isPickKind = (kind: Field['kind']): kind is PickKind => kind === 'channel' || kind === 'role' || kind === 'agent'

export function picksOf(kind: PickKind, value: Kept, available: AvailableChoices): ChoiceGroup[] {
  const groups = groupsIn(kind, available).filter((group) => group.choices.length > 0)
  const known = new Set(groups.flatMap((group) => group.choices.map((choice) => choice.id)))
  const gone = keptPicks(value).filter((pick) => !known.has(pick.id))
  const sign = kind === 'channel' ? '#' : ''
  return gone.length === 0 ? groups : [...groups, { title: 'Not there any more', choices: gone.map((pick) => ({ id: pick.id, label: `${sign}${pick.name} (gone)` })) }]
}
