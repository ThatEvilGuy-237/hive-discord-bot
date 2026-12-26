import type { Command, CommandBody, Field, Option, Tool, WhoMayUse } from '~/shapes.ts'
import { counted } from '../words.ts'

export const WHO: { value: WhoMayUse; title: string }[] = [
  { value: 'everybody', title: 'Everybody' },
  { value: 'caretakers', title: 'Who looks after the server' },
  { value: 'one-role', title: 'Only people with one role' },
]

export interface Rule {
  who: WhoMayUse
  role: string
  onlyIn: string[]
}

export const ruleOf = (command: Command): Rule => ({ who: command.who, role: command.role?.id ?? '', onlyIn: command.onlyIn.map((one) => one.id) })

export const bodyOf = (isOn: boolean, rule: Rule): CommandBody => ({ isOn, who: rule.who, role: rule.who === 'one-role' ? rule.role : undefined, onlyIn: rule.onlyIn })

const NAMED = 2

function placesOf(command: Command): string | null {
  const names = command.onlyIn.map((one) => `#${one.name}`)
  if (names.length === 0) return null
  const more = names.length - NAMED
  return `in ${names.slice(0, NAMED).join(' and ')}${more > 0 ? ` and ${more} more` : ''}`
}

function peopleOf(command: Command): string | null {
  if (command.who === 'everybody') return null
  return command.who === 'one-role' ? `only for ${command.role?.name ?? 'one role'}` : 'only for who looks after the server'
}

const settingsOf = (settings: Field[]) => (settings.length === 0 ? null : counted(settings.length, 'setting').replace(' ', '\u00a0'))

function sentence(parts: (string | null)[], otherwise: string): string {
  const words = parts.filter((one) => one !== null).join(', ')
  return words ? words.charAt(0).toUpperCase() + words.slice(1) : otherwise
}

export function commandLine(command: Command): string {
  if (!command.isOn) return 'Off'
  return sentence([peopleOf(command), placesOf(command), settingsOf(command.settings)], command.isAlwaysThere ? 'For everybody' : 'Nothing to set')
}

export function toolLine(tool: Tool): string {
  if (!tool.isOn) return 'Off'
  return sentence([tool.onlyFor.length > 0 ? `only for ${tool.onlyFor.join(', ')}` : null, tool.readsOnly ? 'only looks' : 'changes something', settingsOf(tool.settings)], '')
}

export function toolName(name: string): string {
  const plain = name.replaceAll('_', ' ')
  return plain.charAt(0).toUpperCase() + plain.slice(1)
}

const KINDS: Record<Option['kind'], string> = { text: 'Words', 'whole-number': 'A number', number: 'A number', 'yes-or-no': 'Yes or no', person: 'Somebody' }

export function optionLine(option: Option): string {
  const kind = option.choices.length > 0 ? option.choices.join(' or ') : KINDS[option.kind]
  if (option.isNeeded) return `${kind}. Always needed.`
  const usual = option.kind === 'yes-or-no' ? (option.usual === 'True' ? 'yes' : 'no') : option.usual
  return usual ? `${kind}. Left out, it is ${usual}.` : `${kind}. May be left out.`
}

const SOMEBODY = 'Jeff'

export function typed(command: Command): string {
  const options = command.options.map((one) => `${one.name}:${one.usual?.toLowerCase() ?? (one.kind === 'person' ? SOMEBODY : '')}`)
  return [`/${command.name}`, ...options].join(' ')
}
