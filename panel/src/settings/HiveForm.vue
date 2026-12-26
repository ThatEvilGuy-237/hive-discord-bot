<script setup lang="ts">
import { computed, ref } from 'vue'
import { api } from '~/api.ts'
import ButtonRow from '~/parts/ButtonRow.vue'
import PushButton from '~/parts/PushButton.vue'
import TextField from '~/parts/TextField.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import { useWork } from '~/remote.ts'
import type { SettingsView } from '~/shapes.ts'

const USUAL = 'https://thehive.thatevilguy.com'

const props = defineProps<{ address?: string; button: string }>()
const emit = defineEmits<{ done: [settings: SettingsView] }>()

const address = ref(props.address ?? USUAL)
const key = ref('')
const { isBusy, trouble, run } = useWork()
const place = computed(() => (address.value.includes('://') ? address.value : `https://${address.value}`))

async function connect() {
  const settings = await run(() => api.useHive(address.value.trim(), key.value.trim()))
  if (!settings) return
  key.value = ''
  emit('done', settings)
}
</script>

<template>
  <form @submit.prevent="connect">
    <TextField v-model="address" label="Where is your Hive?" name="hive-address" type="url" required />
    <TextField v-model="key" label="A key of your Hive" name="hive-key" type="password" placeholder="hive_…" hint="It stays on this machine, sealed. The panel never shows it again." required />
    <p class="how">In the Hive: <strong>Settings</strong>, <strong>Keys</strong>, make one for <strong>every agent</strong>. <a :href="place" target="_blank" rel="noopener">Open the Hive</a></p>
    <TroubleNote v-if="trouble" :words="trouble" />
    <ButtonRow>
      <PushButton type="submit" look="main" :busy="isBusy" :disabled="!address.trim() || !key.trim()">{{ button }}</PushButton>
      <slot />
    </ButtonRow>
  </form>
</template>

<style scoped>
form {
  display: grid;
  gap: 20px;
}

.how {
  color: var(--color-text-dim);
}

.how strong {
  color: var(--color-fg);
  font-weight: 620;
}
</style>
