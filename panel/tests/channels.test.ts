import assert from 'node:assert/strict'
import { test } from 'node:test'
import { bodyOf, choicesIn, draftOf, PRIVATE } from '../src/channels/channel-draft.ts'
import { stepsLeft } from '../src/start/steps.ts'
import type { Agent, Channel, ChannelsView, SettingsView } from '../src/shapes.ts'

const agent = (name: string, problem?: string): Agent => ({ name, displayName: name, knowsPeople: false, asksFirst: false, problem, channels: [] })
const channel = (id: string): Channel => ({ id, name: id, agent: 'raven', way: 'always', listensAlong: false, isOn: true, isPrivate: id === PRIVATE, isGone: false })
const place = (id: string, group: string, isOpen = true, mayWrite = true) => ({ id, name: id, group, isOpen, mayRead: true, mayWrite })
const view: ChannelsView = {
  channels: [channel('kitchen')],
  servers: [{ id: '1', name: 'Night Shift', roles: [], channels: [place('kitchen', 'Out'), place('films', 'Out'), place('plans', 'In', false), place('news', 'In', true, false)] }],
  agents: [agent('mine', 'Only for the owner.'), agent('raven'), agent('owl')],
}

test('a new channel begins with an agent that can answer', () => {
  assert.equal(draftOf(null, '', view.agents).agent, 'raven')
  assert.equal(draftOf(null, '', view.agents, 'owl').agent, 'owl')
  assert.equal(draftOf(null, '', view.agents, 'mine').agent, 'raven')
  assert.equal(draftOf(channel('kitchen'), '', view.agents).way, 'always')
})

test('joining in needs listening, and a private talk needs neither', () => {
  const draft = { id: 'films', agent: 'raven', way: 'something-to-add' as const, listensAlong: false, isOn: false }
  assert.deepEqual(bodyOf(draft), { agent: 'raven', way: 'something-to-add', listensAlong: true, isOn: true })
  assert.deepEqual(bodyOf({ ...draft, id: PRIVATE, listensAlong: true }), { agent: 'raven', way: 'when-asked', listensAlong: false, isOn: true })
})

test('only channels without an agent can be chosen, and the closed ones say so', () => {
  assert.deepEqual(
    choicesIn(view).map((group) => [group.title, group.choices.map((one) => `${one.label}${one.isBlocked ? ' x' : ''}`)]),
    [
      ['Night Shift · Out', ['#films']],
      ['Night Shift · In', ['#plans (closed)', '#news (the bot may not write there) x']],
    ],
  )
})

test('the first start only shows the steps that are left', () => {
  const settings: SettingsView = { hasToken: true, discord: { status: 'on' }, hive: { isOn: true }, ownFaces: false, asksFirst: true, answers: { who: 'the-asker' }, roles: [] }
  assert.deepEqual(stepsLeft(settings, view), [])
  assert.deepEqual(stepsLeft({ ...settings, hasToken: false, discord: { status: 'off' } }, { ...view, channels: [channel(PRIVATE)], servers: [] }), ['discord', 'channel'])
  assert.deepEqual(stepsLeft({ ...settings, discord: { status: 'connecting' } }, view), ['discord'])
  assert.deepEqual(stepsLeft({ ...settings, hive: { isOn: false } }, view), ['hive'])
})
