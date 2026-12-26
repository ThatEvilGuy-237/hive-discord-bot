import type { DiscordView, HiveState } from '~/shapes.ts'

export type State = 'good' | 'busy' | 'bad' | 'off'

export interface StateWords {
  state: State
  words: string
}

export function discordState(discord: Pick<DiscordView, 'status' | 'servers'>): StateWords {
  switch (discord.status) {
    case 'on':
      return { state: 'good', words: discord.servers === 0 ? 'Discord, on no server yet' : 'Discord' }
    case 'connecting':
      return { state: 'busy', words: 'Connecting to Discord' }
    case 'away':
      return { state: 'busy', words: 'Discord is away' }
    case 'refused':
      return { state: 'bad', words: 'Discord says no' }
    default:
      return { state: 'off', words: 'Not on Discord' }
  }
}

export function hiveState(hive: HiveState): StateWords {
  if (hive.isOn) return { state: 'good', words: 'The Hive' }
  return hive.problem ? { state: 'bad', words: 'The Hive does not answer' } : { state: 'off', words: 'No Hive yet' }
}
