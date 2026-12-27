import { ref, shallowRef, type ShallowRef } from 'vue'
import { onNews, type News } from './live.ts'

type RemoteName = 'agents' | 'channels' | 'commands' | 'home' | 'look' | 'practice' | 'settings' | 'settings-forms'

const kept = new Map<RemoteName, ShallowRef>()

function keptRef<T>(name: RemoteName): ShallowRef<T | undefined> {
  const known = kept.get(name) ?? shallowRef<T>()
  kept.set(name, known)
  return known as ShallowRef<T | undefined>
}

export function forgetEverything() {
  kept.clear()
}

export function useRemote<T>(name: RemoteName, load: () => Promise<T>, news?: News) {
  const value = keptRef<T>(name)
  const trouble = ref<string | null>(null)
  let asked = 0
  let shown = 0

  async function refresh() {
    asked += 1
    const mine = asked
    try {
      const fresh = await load()
      if (mine > shown) value.value = fresh
      shown = Math.max(shown, mine)
      trouble.value = null
    } catch (problem) {
      trouble.value = (problem as Error).message
    }
  }

  void refresh()
  if (news) onNews(news, refresh)
  return { value, trouble, refresh }
}

export function useWork() {
  const isBusy = ref(false)
  const trouble = ref<string | null>(null)

  async function run<T>(work: () => Promise<T>): Promise<T | undefined> {
    if (isBusy.value) return undefined
    isBusy.value = true
    trouble.value = null
    try {
      return await work()
    } catch (problem) {
      trouble.value = (problem as Error).message
      return undefined
    } finally {
      isBusy.value = false
    }
  }

  return { isBusy, trouble, run }
}
