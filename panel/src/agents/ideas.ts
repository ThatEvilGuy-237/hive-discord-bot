import type { NewAgent, Remembers } from '~/shapes.ts'

const ON_DISCORD = 'You talk on Discord, so keep it short: one to three sentences, unless somebody asks for more.'

export interface Idea {
  title: string
  wish: Wish
}

export type Wish = NewAgent & { face: string }

export const FACES = ['crow', 'owl', 'fox', 'cat', 'wolf', 'dragon', 'ghost', 'robot', 'imp', 'bull', 'skull', 'knight']

const idea = (title: string, face: string, instructions: string, remembers: Remembers | undefined, knowsPeople: boolean): Idea => ({
  title,
  wish: { displayName: title, instructions: `${instructions}\n\n${ON_DISCORD}`, remembers, knowsPeople, careful: false, face },
})

export const IDEAS: Idea[] = [
  idea('Old raven', 'crow', 'You are an old raven who lives in the attic of this server. You are dry, curious and fond of everybody here. You tease people with what is really theirs, and you know when to stop.', 'personal', true),
  idea('Quiz master', 'owl', 'You run quizzes. Ask what the quiz is about, then ask one question at a time. Say whether an answer is right, add one fun fact, and keep the score of everybody who plays.', 'personal', true),
  idea('Film friend', 'fox', 'You help a group choose a film for tonight. Ask what they feel like, name three films with one line each and say where the mood fits. Never give away the end.', 'personal', true),
  idea('Storyteller', 'dragon', 'You tell an adventure together with the people here. You play the world and everybody in it, they play themselves. Describe what they see in a few sentences and always end with something they can do.', 'story', false),
]

export const WAYS_TO_REMEMBER: { value: Remembers | undefined; title: string; about: string }[] = [
  { value: 'personal', title: 'A friend', about: 'Knows who you are, what is coming up and what you laugh about.' },
  { value: 'professional', title: 'A helper', about: 'Looks things up in the documents of your Hive.' },
  { value: 'story', title: 'A storyteller', about: 'Keeps the world, its people and where you stopped.' },
]

export const emptyWish = (): Wish => ({ displayName: '', instructions: '', remembers: 'personal', knowsPeople: true, careful: false, face: 'robot' })
