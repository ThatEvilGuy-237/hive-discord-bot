import assert from 'node:assert/strict'
import { test } from 'node:test'
import { colourOf, counted, initialOf, WAYS, wayWords, whenWords } from '../src/words.ts'

test('a moment is told the way people say it', () => {
  const now = new Date(2026, 11, 26, 20, 30).getTime()
  const at = (day: number, hour: number, minute: number) => new Date(2026, 11, day, hour, minute).toISOString()
  assert.equal(whenWords(new Date(now - 20_000).toISOString(), now), 'just now')
  assert.equal(whenWords(at(26, 20, 12), now), '18 min ago')
  assert.equal(whenWords(at(26, 9, 5), now), '09:05')
  assert.equal(whenWords(at(25, 21, 40), now), 'yesterday 21:40')
  assert.equal(whenWords(at(20, 8, 0), now), '20 Dec, 08:00')
})

test('counts, faces and ways have words', () => {
  assert.deepEqual([counted(1, 'answer'), counted(3, 'answer')], ['1 answer', '3 answers'])
  assert.equal(colourOf('raven'), colourOf('raven'))
  assert.match(colourOf('shop-helper'), /^var\(--face-[1-6]\)$/)
  assert.deepEqual(['  old raven', '🦊 fox', ''].map(initialOf), ['O', '🦊', '?'])
  assert.equal(new Set(WAYS.map((way) => way.title)).size, 3)
  assert.equal(wayWords('always'), 'Always')
})
