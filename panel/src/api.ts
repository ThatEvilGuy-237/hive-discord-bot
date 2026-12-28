import type {
  Agent, AgentsView, AppIcons, Channel, ChannelBody, ChannelsView, Command, CommandBody, CommandsView, DiaryEntry, Draft, HomeView, LookView, NewAgent, SettingsFormsView, PracticeView, SavedLook, SettingsCard, SettingsView,
  SpeakWay, StartView, Tool, WhoAnswers,
} from './shapes.ts'

export class Refusal extends Error {
  readonly status: number

  constructor(words: string, status: number) {
    super(words)
    this.status = status
  }
}

type Leave = () => void
let whenSignedOut: Leave = () => {}

export function onSignedOut(leave: Leave) {
  whenSignedOut = leave
}

type Method = 'GET' | 'POST' | 'PUT' | 'DELETE'

async function send(method: Method, path: string, body?: unknown): Promise<Response> {
  const isPicture = body instanceof Blob
  const headers: Record<string, string> = body === undefined ? {} : { 'Content-Type': isPicture ? body.type : 'application/json' }
  try {
    return await fetch(`/api/${path}`, { method, headers, body: isPicture ? body : JSON.stringify(body) })
  } catch {
    throw new Refusal('The bot does not answer. Is it still running?', 0)
  }
}

async function ask<T>(method: Method, path: string, body?: unknown): Promise<T> {
  const answer = await send(method, path, body)
  const text = await answer.text()
  const given = text.startsWith('{') || text.startsWith('[') ? JSON.parse(text) : undefined
  if (answer.ok) return given as T
  if (answer.status === 401) whenSignedOut()
  throw new Refusal(given?.title ?? 'That did not work. Try it again.', answer.status)
}

const inPath = encodeURIComponent

export const api = {
  start: () => ask<StartView>('GET', 'start'),
  begin: (code: string, password: string) => ask<void>('POST', 'start', { code, password }),
  signIn: (password: string) => ask<void>('POST', 'sign-in', { password }),
  signOut: () => ask<void>('POST', 'sign-out'),
  changePassword: (old: string, fresh: string) => ask<void>('PUT', 'password', { old, new: fresh }),

  home: () => ask<HomeView>('GET', 'home'),
  diary: (before: number) => ask<DiaryEntry[]>('GET', `diary?before=${before}`),

  channels: () => ask<ChannelsView>('GET', 'channels'),
  saveChannel: (id: string, body: ChannelBody) => ask<Channel>('PUT', `channels/${inPath(id)}`, body),
  removeChannel: (id: string) => ask<void>('DELETE', `channels/${inPath(id)}`),

  commands: () => ask<CommandsView>('GET', 'commands'),
  saveCommand: (name: string, body: CommandBody) => ask<Command>('PUT', `commands/${inPath(name)}`, body),
  saveTool: (name: string, isOn: boolean, settings?: Draft) => ask<Tool>('PUT', `tools/${inPath(name)}`, { isOn, settings }),

  agents: () => ask<AgentsView>('GET', 'agents'),
  makeAgent: (wish: NewAgent) => ask<Agent>('POST', 'agents', wish),
  changeFace: (agent: string, picture: Blob) => ask<void>('PUT', `agents/${inPath(agent)}/picture`, picture),

  practice: () => ask<PracticeView>('GET', 'practice'),
  beginPractice: (agent: string, way: SpeakWay) => ask<PracticeView>('PUT', 'practice', { agent, way }),
  startOver: () => ask<PracticeView>('DELETE', 'practice'),
  say: (person: string, text: string, isForTheAgent: boolean) => ask<PracticeView>('POST', 'practice/lines', { person, text, isForTheAgent }),
  answer: (question: string, person: string, isYes: boolean, words?: string) => ask<PracticeView>('POST', `practice/questions/${question}`, { person, isYes, words }),

  look: () => ask<LookView>('GET', 'look'),
  saveLook: (look: SavedLook) => ask<LookView>('PUT', 'look', look),
  saveAppIcons: (icons: AppIcons) => ask<void>('PUT', 'look/icons', icons),
  removeLook: () => ask<LookView>('DELETE', 'look'),

  settingsForms: () => ask<SettingsFormsView>('GET', 'settings-forms'),
  saveSettingsForm: (name: string, changes: Draft) => ask<SettingsCard>('PUT', `settings-forms/${inPath(name)}`, changes),

  settings: () => ask<SettingsView>('GET', 'settings'),
  useDiscord: (token: string) => ask<SettingsView>('PUT', 'settings/discord', { token }),
  connectAgain: () => ask<SettingsView>('POST', 'settings/discord/again'),
  leaveDiscord: () => ask<SettingsView>('DELETE', 'settings/discord'),
  useHive: (address: string, key: string) => ask<SettingsView>('PUT', 'settings/hive', { address, key }),
  leaveHive: () => ask<SettingsView>('DELETE', 'settings/hive'),
  useFaces: (ownFaces: boolean) => ask<SettingsView>('PUT', 'settings/faces', { ownFaces }),
  changeAsking: (asksFirst: boolean) => ask<SettingsView>('PUT', 'settings/asking', { asksFirst }),
  changeAnswers: (who: WhoAnswers, role?: string) => ask<SettingsView>('PUT', 'settings/answers', { who, role }),
  changeName: (name: string) => ask<SettingsView>('PUT', 'settings/name', { name }),
  changePicture: (picture: Blob) => ask<SettingsView>('PUT', 'settings/picture', picture),
}
