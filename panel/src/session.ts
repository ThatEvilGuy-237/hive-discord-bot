import { api } from './api.ts'
import { forgetEverything } from './remote.ts'
import type { StartView } from './shapes.ts'

let known: StartView | null = null

export async function readSession(): Promise<StartView> {
  known ??= await api.start()
  return known
}

export function isNowSignedIn() {
  known = { isNew: false, isSignedIn: true }
}

export function isNowSignedOut() {
  known = null
  forgetEverything()
}
