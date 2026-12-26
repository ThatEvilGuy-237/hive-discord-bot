import assert from 'node:assert/strict'
import { readFileSync } from 'node:fs'
import { test } from 'node:test'
import { DESIGNS, designFrom } from '@evil-ui/design'
import { fileOf, fontChoices, movedIn, titleOf } from '../src/look/names.ts'
import { paint } from '../src/look/paint.ts'

const inBot = (name: string) => readFileSync(new URL(`../../bot/${name}`, import.meta.url), 'utf8')
const [plum] = DESIGNS.map(designFrom) as [ReturnType<typeof designFrom>]

test('the file of the bot is a design that the panel can read, and copying gives the same file', () => {
  assert.equal(fileOf(designFrom(JSON.parse(inBot('design.json')))), inBot('design.json'))
})

test('a ready design has a name, and anything else is your own', () => {
  assert.equal(titleOf(plum), 'Plum')
  assert.equal(titleOf({ ...plum, corners: plum.corners + 1 }), 'Your own')
})

test('the mark wears any colours, and has its own when there are none', () => {
  const mark = inBot('mark.svg')
  const own = paint(mark, (_name, usual) => usual)
  assert.doesNotMatch(own, /var\(/)
  assert.match(own, /fill="#ffb53e"/)
  assert.match(paint(mark, (name) => (name === '--color-accent' ? '#112233' : '#445566')), /fill="#112233"[^]*stroke="#445566"/)
  assert.equal(paint('a var(--color-bg) and var(--r-1, 4px)', () => '#000000'), 'a #000000 and var(--r-1, 4px)')
})

test('letters that are not in the list keep their place in it', () => {
  const own = '"Comic Neue", cursive'
  assert.equal(fontChoices('Lexend').length, 5)
  assert.deepEqual(fontChoices(own).at(-1), { value: own, title: 'Comic Neue', font: own })
})

test('a colour that nobody could read is moved, and the page says so', () => {
  assert.deepEqual(movedIn(plum), { cards: undefined, words: undefined })
  assert.match(movedIn({ ...plum, surface: '#ffffff' }).cards ?? '', /darker/)
  assert.match(movedIn({ ...plum, accent: '#101040' }).words ?? '', /lighter/)
  assert.match(movedIn({ ...plum, mode: 'light', surface: '#ffffff', accent: '#ffe600' }).words ?? '', /darker/)
})
