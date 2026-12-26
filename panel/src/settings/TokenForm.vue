<script setup lang="ts">
import { ref } from 'vue'
import { api } from '~/api.ts'
import ButtonRow from '~/parts/ButtonRow.vue'
import PushButton from '~/parts/PushButton.vue'
import TextField from '~/parts/TextField.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import { useWork } from '~/remote.ts'
import type { SettingsView } from '~/shapes.ts'

defineProps<{ button: string }>()
const emit = defineEmits<{ done: [settings: SettingsView] }>()

const token = ref('')
const { isBusy, trouble, run } = useWork()

async function connect() {
  const settings = await run(() => api.useDiscord(token.value.trim()))
  if (!settings) return
  token.value = ''
  emit('done', settings)
}
</script>

<template>
  <form @submit.prevent="connect">
    <ol>
      <li><span><a href="https://discord.com/developers/applications" target="_blank" rel="noopener">Open the bots page of Discord</a> and press <strong>New Application</strong>.</span></li>
      <li><span>On the page <strong>Bot</strong>, switch on <strong>Message Content Intent</strong>.</span></li>
      <li><span>On the same page, press <strong>Reset Token</strong> and copy what it shows.</span></li>
    </ol>
    <TextField v-model="token" label="The token of your bot" name="discord-token" type="password" hint="It stays on this machine, sealed. Whoever has it can speak as your bot, so never send it to anybody." required />
    <TroubleNote v-if="trouble" :words="trouble" />
    <ButtonRow>
      <PushButton type="submit" look="main" :busy="isBusy" :disabled="!token.trim()">{{ button }}</PushButton>
      <slot />
    </ButtonRow>
  </form>
</template>

<style scoped>
form {
  display: grid;
  gap: 20px;
}

ol {
  display: grid;
  gap: 12px;
  counter-reset: step;
}

li {
  display: grid;
  grid-template-columns: 34px minmax(0, 1fr);
  gap: 12px;
  align-items: center;
  counter-increment: step;
}

li::before {
  content: counter(step);
  display: grid;
  place-items: center;
  height: 34px;
  border-radius: var(--r-face);
  background: var(--color-surface-hi);
  color: var(--color-accent-text);
  font-weight: 720;
}

strong {
  font-weight: 640;
}
</style>
