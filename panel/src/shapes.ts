import type { Design, Tokens } from '@evil-ui/design'

export type SpeakWay = 'when-asked' | 'always' | 'something-to-add'
export type DiscordStatus = 'off' | 'connecting' | 'on' | 'away' | 'refused'
export type DiaryKind = 'answered' | 'joined-in' | 'said-nothing' | 'asked-first' | 'got-a-reply' | 'went-wrong' | 'connected' | 'away'
export type WhoAnswers = 'the-asker' | 'everybody' | 'one-role'
export type Remembers = 'professional' | 'personal' | 'story'
export type WhoMayUse = 'everybody' | 'caretakers' | 'one-role'
export type OptionKind = 'text' | 'whole-number' | 'number' | 'yes-or-no' | 'person'
export type FieldKind = 'switch' | 'whole-number' | 'number' | 'text' | 'secret' | 'choice' | 'time' | 'list' | 'channel' | 'role' | 'agent'

export type PickKind = Extract<FieldKind, 'channel' | 'role' | 'agent'>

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
  asksFirst: boolean
  problem?: string
  page?: string
  picture?: string
  channels: { name: string; isPrivate: boolean }[]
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
  roles: Picked[]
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
  hiveHost?: string
}

export interface Picked {
  id: string
  name: string
}

export type FieldValue = boolean | number | string | string[] | null

export interface Field {
  name: string
  title: string
  kind: FieldKind
  value: FieldValue | Picked | Picked[]
  usual: FieldValue | Picked | Picked[]
  hint?: string
  group?: string
  isMany: boolean
  mayBeEmpty: boolean
  least?: number
  most?: number
  longest?: number
  lines: number
  choices: { value: string; title: string }[]
  marks: string[]
}

export type Draft = Record<string, FieldValue>

export interface AvailableChoices {
  servers: Server[]
  agents: Agent[]
}

export interface Option {
  name: string
  about: string
  kind: OptionKind
  isNeeded: boolean
  usual?: string | number | boolean
  choices: string[]
}

export interface Command {
  name: string
  about: string
  isOn: boolean
  isAlwaysThere: boolean
  isOnlyForYou: boolean
  who: WhoMayUse
  role?: Picked
  onlyIn: Picked[]
  options: Option[]
  settings: Field[]
}

export interface Tool {
  name: string
  about: string
  isOn: boolean
  readsOnly: boolean
  asksFirst: boolean
  onlyFor: string[]
  settings: Field[]
}

export interface CommandsView extends AvailableChoices {
  commands: Command[]
  tools: Tool[]
}

export interface CommandBody {
  isOn: boolean
  who: WhoMayUse
  role?: string
  onlyIn: string[]
  settings?: Draft
}

export interface LookView {
  design?: Design
  made?: string
  icons?: string
}

export interface AppIcons {
  from: string
  pictures: Record<string, string>
}

export interface SavedLook {
  design: Design
  made: string
  tokens: Tokens
}

export interface SettingsCard {
  name: string
  title: string
  settings: Field[]
}

export interface SettingsFormsView extends AvailableChoices {
  all: SettingsCard[]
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
  isCommand: boolean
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
  asksFirst: boolean
  answers: { who: WhoAnswers; role?: string; roleName?: string }
  roles: { id: string; name: string; serverName: string }[]
}
