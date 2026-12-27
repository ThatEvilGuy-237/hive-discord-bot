import type { Choice, ChoiceGroup } from '~/parts/picks.ts'
import type { Agent, Channel, ChannelBody, ChannelsView, ServerChannel } from '~/shapes.ts'

export const PRIVATE = 'private'

export interface Draft extends ChannelBody {
  id: string
}

function firstOf(agents: Agent[], wanted?: string) {
  const usable = agents.filter((agent) => !agent.problem)
  return (usable.find((agent) => agent.name === wanted) ?? usable[0])?.name ?? ''
}

export function draftOf(channel: Channel | null, id: string, agents: Agent[], wanted?: string): Draft {
  if (channel) return { id: channel.id, agent: channel.agent, way: channel.way, listensAlong: channel.listensAlong, isOn: channel.isOn }
  return { id, agent: firstOf(agents, wanted), way: 'when-asked', listensAlong: true, isOn: true }
}

export function bodyOf(draft: Draft): ChannelBody {
  const isPrivate = draft.id === PRIVATE
  return { agent: draft.agent, way: isPrivate ? 'when-asked' : draft.way, listensAlong: !isPrivate && (draft.listensAlong || draft.way === 'something-to-add'), isOn: true }
}

function choiceOf(channel: ServerChannel): Choice {
  const isBlocked = !channel.mayRead || !channel.mayWrite
  const extra = isBlocked ? ' (the bot may not write there)' : channel.isOpen ? '' : ' (closed)'
  return { id: channel.id, label: `#${channel.name}${extra}`, isBlocked }
}

export function choicesIn(view: ChannelsView): ChoiceGroup[] {
  const taken = new Set(view.channels.map((channel) => channel.id))
  const groups: ChoiceGroup[] = []
  for (const server of view.servers) {
    for (const channel of server.channels) {
      if (taken.has(channel.id)) continue
      const title = [server.name, channel.group].filter(Boolean).join(' · ')
      const group = groups.find((known) => known.title === title) ?? { title, choices: [] }
      if (group.choices.length === 0) groups.push(group)
      group.choices.push(choiceOf(channel))
    }
  }
  return groups
}

export const channelNamed = (view: ChannelsView, id: string) => view.servers.flatMap((server) => server.channels).find((channel) => channel.id === id)
