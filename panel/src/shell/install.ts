import { computed, ref, shallowRef } from 'vue'

const LATER = 'bot-install-later'
const REST = 30 * 24 * 3_600_000

interface InstallQuestion extends Event {
  prompt: () => Promise<{ outcome: 'accepted' | 'dismissed' }>
}

const question = shallowRef<InstallQuestion | null>(null)
const isResting = ref(Date.now() < Number(localStorage.getItem(LATER) ?? 0))

export function listenForInstall() {
  window.addEventListener('beforeinstallprompt', (event) => {
    event.preventDefault()
    question.value = event as InstallQuestion
  })
  window.addEventListener('appinstalled', () => (question.value = null))
}

export function useInstall() {
  const canInstall = computed(() => question.value !== null)
  const asks = computed(() => canInstall.value && !isResting.value)

  function notNow() {
    localStorage.setItem(LATER, String(Date.now() + REST))
    isResting.value = true
  }

  async function install() {
    const asked = question.value
    question.value = null
    if ((await asked?.prompt())?.outcome === 'dismissed') notNow()
  }

  return { canInstall, asks, install, notNow }
}
