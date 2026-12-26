const OFFLINE = 'bot-offline-__NAME__'
const PAGE = '/offline.html'
const PARTS = __PARTS__
const CHANGING = ['/icons/icon.svg', '/design.css']

self.addEventListener('install', (event) => {
  event.waitUntil(caches.open(OFFLINE).then((cache) => cache.addAll(PARTS.map((part) => new Request(part, { cache: 'reload' })))))
  self.skipWaiting()
})

self.addEventListener('activate', (event) => {
  event.waitUntil(clean())
})

async function clean() {
  const names = await caches.keys()
  await Promise.all(names.filter((name) => name !== OFFLINE).map((name) => caches.delete(name)))
  await self.clients.claim()
}

async function fromNetworkOr(request, fallback) {
  try {
    const fresh = await fetch(request)
    if (fresh.ok && CHANGING.includes(fallback)) await (await caches.open(OFFLINE)).put(fallback, fresh.clone())
    return fresh
  } catch {
    return (await caches.match(fallback)) ?? Response.error()
  }
}

self.addEventListener('fetch', (event) => {
  const { pathname, origin } = new URL(event.request.url)
  if (event.request.mode === 'navigate') event.respondWith(fromNetworkOr(event.request, PAGE))
  else if (origin === self.location.origin && PARTS.includes(pathname)) event.respondWith(fromNetworkOr(event.request, pathname))
})
