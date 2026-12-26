const LOOK_EVERY = 5_000

async function look() {
  if (document.visibilityState !== 'visible') return
  const answer = await fetch('/version.json', { cache: 'no-store' }).catch(() => null)
  if (answer?.ok) location.reload()
}

setInterval(look, LOOK_EVERY)
window.addEventListener('online', look)
document.addEventListener('visibilitychange', look)
