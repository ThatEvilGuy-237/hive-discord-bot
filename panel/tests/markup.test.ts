import assert from 'node:assert/strict'
import { test } from 'node:test'
import { piecesOf } from '../src/parts/markup.ts'

const told = (text: string) => piecesOf(text).map((piece) => `${piece.kind}:${piece.text}`)

test('the marks of Discord become words with a shape', () => {
  assert.deepEqual(told('**Bold** and *soft* and `code`'), ['strong:Bold', 'plain: and ', 'em:soft', 'plain: and ', 'code:code'])
  assert.deepEqual(told('It is _here_ in bring_to_party'), ['plain:It is ', 'em:here', 'plain: in bring_to_party'])
  assert.deepEqual(told('2 * 3 * 4 = 24'), ['plain:2 * 3 * 4 = 24'])
})

test('only real addresses become links', () => {
  assert.deepEqual(piecesOf('See [the page](https://example.test/a).'), [
    { kind: 'plain', text: 'See ' },
    { kind: 'link', text: 'the page', to: 'https://example.test/a' },
    { kind: 'plain', text: '.' },
  ])
  assert.deepEqual(told('[press](javascript:alert(1))'), ['plain:[press](javascript:alert(1))'])
})
