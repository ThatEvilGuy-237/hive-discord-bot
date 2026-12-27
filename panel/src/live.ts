import { onScopeDispose } from 'vue'

export type News = 'home' | 'practice' | 'look'

const listeners = new Map<News, Set<() => void>>([
  ['home', new Set()],
  ['practice', new Set()],
  ['look', new Set()],
])
let line: EventSource | null = null
let wasAway = false
let isWatching = false

const tell = (what: News) => listeners.get(what)?.forEach((listener) => listener())
const isNeeded = () => [...listeners.values()].some((group) => group.size > 0)

function open() {
  if (line || document.hidden || !isNeeded()) return
  line = new EventSource('/api/live')
  line.addEventListener('open', () => {
    if (wasAway) for (const what of listeners.keys()) tell(what)
    wasAway = false
  })
  line.addEventListener('error', () => (wasAway = true))
  line.addEventListener('news', ({ data }) => {
    if (listeners.has(data)) tell(data)
  })
}

function close() {
  if (!line) return
  line.close()
  line = null
  wasAway = isNeeded()
}

function watchThePage() {
  if (isWatching) return
  isWatching = true
  document.addEventListener('visibilitychange', () => (document.hidden ? close() : open()))
  addEventListener('pagehide', close)
  addEventListener('pageshow', open)
}

export function onNews(what: News, listener: () => void) {
  listeners.get(what)?.add(listener)
  watchThePage()
  open()
  onScopeDispose(() => {
    listeners.get(what)?.delete(listener)
    if (!isNeeded()) close()
  })
}
