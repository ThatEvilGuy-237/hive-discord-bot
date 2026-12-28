import assert from 'node:assert/strict'
import { test } from 'node:test'
import { bodyOf, commandLine, optionLine, ruleOf, toolLine, toolName, typed } from '../src/commands/commands.ts'
import type { Command, Field, Option, Tool } from '../src/shapes.ts'

const option = (name: string, more: Partial<Option> = {}): Option => ({ name, about: name, kind: 'text', isNeeded: false, choices: [], ...more })
const command: Command = {
  name: 'roll',
  about: 'Roll some dice',
  isOn: true,
  isAlwaysThere: false,
  isOnlyForYou: false,
  who: 'everybody',
  onlyIn: [],
  options: [option('sides', { kind: 'whole-number', usual: 20 }), option('loud', { kind: 'yes-or-no', usual: false })],
  settings: [],
}
const tool: Tool = { name: 'bring_to_party', about: 'Writes it down', isOn: true, readsOnly: false, asksFirst: true, onlyFor: [], settings: [{} as Field, {} as Field] }

test('one line says who, where and how much there is to set', () => {
  const games = { id: '1', name: 'games' }
  assert.equal(commandLine(command), 'Nothing to set')
  assert.equal(commandLine({ ...command, isOn: false }), 'Off')
  assert.equal(commandLine({ ...command, who: 'one-role', role: { id: '9', name: 'Hosts' }, onlyIn: [games], settings: [{} as Field] }), 'Only for Hosts, in #games, 1\u00a0setting')
  assert.equal(commandLine({ ...command, who: 'caretakers', onlyIn: [games, games, games] }), 'Only for who looks after the server, in #games and #games and 1 more')
  assert.equal(toolLine(tool), 'Changes something, 2\u00a0settings')
  assert.equal(toolLine({ ...tool, readsOnly: true, onlyFor: ['raven'], settings: [] }), 'Only for raven, only looks')
  assert.equal(toolName(tool.name), 'Bring to party')
})

test('a field says what fits and what happens without it', () => {
  assert.deepEqual(command.options.map(optionLine), ['A number. Left out, it is 20.', 'Yes or no. Left out, it is no.'])
  assert.equal(optionLine(option('what', { isNeeded: true })), 'Words. Always needed.')
  assert.equal(optionLine(option('size', { choices: ['Small', 'Large'], usual: 'Large' })), 'Small or Large. Left out, it is Large.')
  assert.equal(typed(command), '/roll sides:20 loud:false')
})

test('a role only counts when it is asked for', () => {
  const rule = { ...ruleOf(command), role: '9' }
  assert.deepEqual(bodyOf(true, rule), { isOn: true, who: 'everybody', role: undefined, onlyIn: [] })
  assert.equal(bodyOf(false, { ...rule, who: 'one-role' }).role, '9')
})
