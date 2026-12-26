import { onScopeDispose } from 'vue'

export type News = 'home' | 'practice'

const listeners = new Map<News, Set<() => void>>([
  ['home', new Set()],
  ['practice', new Set()],
])
let line: EventSource | null = null

const tell = (what: News) => listeners.get(what)?.forEach((one) => one())
const isNeeded = () => [...listeners.values()].some((group) => group.size > 0)

function open() {
  line = new EventSource('/api/live')
  let wasAway = false
  line.addEventListener('open', () => {
    if (wasAway) for (const what of listeners.keys()) tell(what)
    wasAway = false
  })
  line.addEventListener('error', () => (wasAway = true))
  line.addEventListener('news', ({ data }) => {
    if (listeners.has(data)) tell(data)
  })
}

export function onNews(what: News, listener: () => void) {
  listeners.get(what)?.add(listener)
  if (!line) open()
  onScopeDispose(() => {
    listeners.get(what)?.delete(listener)
    if (isNeeded()) return
    line?.close()
    line = null
  })
}
