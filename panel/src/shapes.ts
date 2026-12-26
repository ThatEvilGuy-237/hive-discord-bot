export type SpeakWay = 'when-asked' | 'always' | 'something-to-add'
export type DiscordStatus = 'off' | 'connecting' | 'on' | 'away' | 'refused'
export type DiaryKind = 'answered' | 'joined-in' | 'said-nothing' | 'asked-first' | 'got-a-reply' | 'went-wrong' | 'connected' | 'away'
export type WhoAnswers = 'the-asker' | 'everybody' | 'one-role'
export type Remembers = 'professional' | 'personal' | 'story'

export interface StartView {
  isNew: boolean
  isSignedIn: boolean
}

export interface DiscordView {
  status: DiscordStatus
  problem?: string
  name?: string
  pictureUrl?: string
  inviteLink?: string
  settingsLink?: string
  servers: number
}

export interface HiveState {
  isOn: boolean
  host?: string
  problem?: string
}

export interface Channel {
  id: string
  name: string
  serverName?: string
  agent: string
  way: SpeakWay
  listensAlong: boolean
  isOn: boolean
  isPrivate: boolean
  isGone: boolean
}

export interface Agent {
  name: string
  displayName: string
  remembers?: Remembers
  knowsPeople: boolean
  careful: boolean
  problem?: string
  page?: string
  picture?: string
  channels: string[]
}

export interface DiaryEntry {
  number: number
  at: string
  kind: DiaryKind
  text: string
  place?: string
  placeName?: string
  agent?: string
  person?: string
  times: number
  page?: string
}

export interface HomeView {
  discord: DiscordView
  hive: HiveState
  today: { answered: number; joinedIn: number; wentWrong: number }
  openQuestions: number
  channels: Channel[]
  agents: Agent[]
  diary: DiaryEntry[]
}

export interface ServerChannel {
  id: string
  name: string
  group?: string
  mayRead: boolean
  mayWrite: boolean
  isOpen: boolean
}

export interface Server {
  id: string
  name: string
  pictureUrl?: string
  channels: ServerChannel[]
}

export interface ChannelsView {
  channels: Channel[]
  servers: Server[]
  agents: Agent[]
  inviteLink?: string
}

export interface ChannelBody {
  agent: string
  way: SpeakWay
  listensAlong: boolean
  isOn: boolean
}

export interface AgentsView {
  agents: Agent[]
  tools: { name: string; about: string; readsOnly: boolean; onlyFor: string[] }[]
  commands: { name: string; about: string }[]
  hiveHost?: string
}

export interface NewAgent {
  displayName: string
  instructions: string
  remembers?: Remembers
  knowsPeople: boolean
  careful: boolean
  face?: string
}

export interface PracticeLine {
  number: number
  name: string
  isAgent: boolean
  text: string
  isOnlyForYou: boolean
  question?: { id: string; isYesOrNo: boolean; choices: string[]; outcome?: string }
}

export interface PracticeView {
  agent?: string
  way: SpeakWay
  people: string[]
  lines: PracticeLine[]
  isTyping: boolean
}

export interface BotCard {
  id: string
  name: string
  pictureUrl: string
  readsMessages: boolean
  inviteLink: string
  settingsLink: string
}

export interface SettingsView {
  hasToken: boolean
  bot?: BotCard
  discord: { status: DiscordStatus; problem?: string }
  hive: HiveState
  hiveAddress?: string
  ownFaces: boolean
  answers: { who: WhoAnswers; role?: string; roleName?: string }
  roles: { id: string; name: string; serverName: string }[]
}
