import { onScopeDispose, ref } from 'vue'

const LOOK_EVERY = 5 * 60_000
const VERSION_FILE = '/version.json'

async function builtThere(): Promise<string | null> {
  try {
    const answer = await fetch(VERSION_FILE, { cache: 'no-store' })
    const version = (await answer.json()) as { build?: string }
    return version.build ?? null
  } catch {
    return null
  }
}

export function useNewVersion() {
  const isThere = ref(false)
  const isBusy = ref(false)

  async function look() {
    if (document.visibilityState !== 'visible') return
    const build = await builtThere()
    if (build) isThere.value = build !== __BUILD__
  }

  async function update() {
    isBusy.value = true
    const worker = await navigator.serviceWorker?.getRegistration().catch(() => undefined)
    await worker?.update().catch(() => undefined)
    location.reload()
  }

  void look()
  const timer = setInterval(look, LOOK_EVERY)
  document.addEventListener('visibilitychange', look)
  onScopeDispose(() => {
    clearInterval(timer)
    document.removeEventListener('visibilitychange', look)
  })

  return { isThere, isBusy, update }
}
