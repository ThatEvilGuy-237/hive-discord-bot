import assert from 'node:assert/strict'
import { test } from 'node:test'
import { backWords, changedIn, changesOf, draftOf, picksOf, rangeWords, sectionsOf, timeWords, unitOf } from '../src/fields/fields.ts'
import type { AvailableChoices, Field } from '../src/shapes.ts'

const field = (name: string, kind: Field['kind'], value: Field['value'], more: Partial<Field> = {}): Field => ({ name, title: name, kind, value, usual: value, isMany: false, mayBeEmpty: false, lines: 1, choices: [], marks: [], ...more })
const fields = [
  field('most', 'whole-number', 7, { usual: 5, least: 1, most: 10 }),
  field('wait', 'time', 90, { usual: 600, least: 30, most: 7200, group: 'Pauses' }),
  field('menu', 'list', ['soup'], { isMany: true, usual: ['soup'] }),
  field('kitchen', 'channel', { id: '2', name: 'kitchen' }, { usual: null, mayBeEmpty: true }),
  field('cooks', 'role', [{ id: '9', name: 'Cooks' }], { usual: [], isMany: true }),
]
const available: AvailableChoices = {
  servers: [{ id: '1', name: 'Night Shift', roles: [{ id: '8', name: 'Hosts' }], channels: [{ id: '2', name: 'kitchen', group: 'Out', mayRead: true, mayWrite: true, isOpen: true }] }],
  agents: [{ name: 'raven', displayName: 'Old raven', knowsPeople: true, asksFirst: true, channels: [] }],
}

test('only what changed is sent, and a choice travels as its number', () => {
  const draft = draftOf(fields)
  assert.deepEqual(draft, { most: 7, wait: 90, menu: ['soup'], kitchen: '2', cooks: ['9'] })
  assert.deepEqual(changesOf(fields, draft), {})
  assert.deepEqual(changesOf(fields, { ...draft, most: 3, menu: ['soup', 'cake'], kitchen: null }), { most: 3, menu: ['soup', 'cake'], kitchen: null })
  assert.equal(changedIn(fields), 4)
})

test('a time is told in the biggest unit that fits', () => {
  assert.deepEqual([0, 20, 90, 60, 600, 5400, 7200, 86_400].map(timeWords), ['0 seconds', '20 seconds', '90 seconds', '1 minute', '10 minutes', '90 minutes', '2 hours', '1 day'])
  assert.equal(unitOf(3600), 'hour')
  assert.equal(rangeWords(fields[1]!), 'From 30 seconds to 2 hours')
  assert.equal(rangeWords(fields[0]!), 'From 1 to 10')
  assert.equal(rangeWords(fields[2]!), undefined)
})

test('the way back names a short value', () => {
  assert.deepEqual([backWords(fields[0]!, 7), backWords(fields[0]!, 5), backWords(fields[1]!, 90), backWords(fields[2]!, [])], ['Back to 5', null, 'Back to 10 minutes', 'Back to the first list'])
})

test('groups keep their order', () => {
  assert.deepEqual(sectionsOf(fields).map((one) => [one.title, one.fields.length]), [['', 4], ['Pauses', 1]])
})

test('what is gone from Discord can still be seen', () => {
  assert.deepEqual(picksOf('channel', { id: '2', name: 'kitchen' }, available), [{ title: 'Night Shift · Out', choices: [{ id: '2', label: '#kitchen' }] }])
  assert.deepEqual(picksOf('role', [{ id: '9', name: 'Cooks' }], available).at(-1), { title: 'Not there any more', choices: [{ id: '9', label: 'Cooks (gone)' }] })
  assert.deepEqual(picksOf('agent', null, available), [{ title: '', choices: [{ id: 'raven', label: 'Old raven' }] }])
})
