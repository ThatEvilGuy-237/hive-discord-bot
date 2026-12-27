import type { ChannelsView, SettingsView } from '~/shapes.ts'

export type Step = 'hive' | 'discord' | 'channel'

export function stepsLeft(settings: SettingsView, channels: ChannelsView): Step[] {
  const isThere = settings.discord.status === 'on' && channels.servers.length > 0
  const steps: Step[] = []
  if (!settings.hive.isOn) steps.push('hive')
  if (!settings.hasToken || !isThere) steps.push('discord')
  if (channels.channels.every((channel) => channel.isPrivate)) steps.push('channel')
  return steps
}
