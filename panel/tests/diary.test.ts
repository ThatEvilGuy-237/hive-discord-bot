import assert from 'node:assert/strict'
import { test } from 'node:test'
import { gather, headOf } from '../src/home/diary.ts'
import type { DiaryEntry, DiaryKind } from '../src/shapes.ts'

const entry = (number: number, kind: DiaryKind, place = 'kitchen', more: Partial<DiaryEntry> = {}): DiaryEntry => ({ number, kind, place, at: '2026-12-26T20:00:00Z', text: '', agent: 'Old raven', times: 1, ...more })

test('keeping quiet many times is one line', () => {
  const lines = gather([entry(5, 'said-nothing'), entry(4, 'said-nothing'), entry(3, 'said-nothing', 'attic'), entry(2, 'answered'), entry(1, 'said-nothing')])
  assert.deepEqual(lines.map((line) => [line.entry.number, line.times]), [[5, 2], [3, 1], [2, 1], [1, 1]])
  assert.equal(headOf(lines[0]!), 'Old raven listened and had nothing to add, 2 times')
})

test('every line says who did what', () => {
  assert.equal(headOf({ entry: entry(1, 'answered', 'kitchen', { person: 'Mira' }), times: 1 }), 'Old raven answered Mira')
  assert.equal(headOf({ entry: entry(1, 'went-wrong'), times: 14 }), 'Something went wrong, 14 times')
  assert.equal(headOf({ entry: entry(1, 'connected', 'kitchen', { text: 'Raven' }), times: 1 }), 'Raven is on Discord')
})
