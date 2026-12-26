<script setup lang="ts">
import { computed } from 'vue'
import { api } from '~/api.ts'
import PushButton from '~/parts/PushButton.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import { useWork } from '~/remote.ts'
import type { ChannelsView, SettingsView } from '~/shapes.ts'

const props = defineProps<{ settings: SettingsView; channels: ChannelsView }>()
const emit = defineEmits<{ again: [] }>()

const { isBusy, trouble, run } = useWork()

const bot = computed(() => props.settings.bot)
const isConnecting = computed(() => props.settings.discord.status === 'connecting' || props.settings.discord.status === 'away')
const problem = computed(() => props.settings.discord.problem ?? (bot.value?.readsMessages === false ? 'The switch "Message Content Intent" is still off, so your bot cannot read what people write.' : null))

async function again() {
  await run(api.connectAgain)
  emit('again')
}
</script>

<template>
  <div v-if="bot" class="invite">
    <p class="who">
      <img :src="bot.pictureUrl" alt="" width="56" height="56">
      <span><strong>{{ bot.name }}</strong><span>{{ problem ? 'Almost there' : isConnecting ? 'Connecting to Discord' : 'Discord knows it' }}</span></span>
    </p>
    <TroubleNote v-if="problem" :words="problem">
      <PushButton :href="bot.settingsLink" icon="open">Open its page</PushButton>
      <PushButton icon="again" :busy="isBusy" @click="again">I switched it on</PushButton>
    </TroubleNote>
    <TroubleNote v-else-if="trouble" :words="trouble" />
    <template v-else-if="!isConnecting">
      <PushButton look="main" :href="bot.inviteLink" icon="plus">Add it to your server</PushButton>
      <p class="wait" role="status">This page goes on by itself as soon as it is there.</p>
    </template>
  </div>
</template>

<style scoped>
.invite {
  display: grid;
  gap: 20px;
}

.who {
  display: flex;
  align-items: center;
  gap: 16px;
}

.who span {
  display: grid;
  color: var(--color-text-dim);
}

.who strong {
  color: var(--color-fg);
  font-size: 1.15rem;
}

img {
  border-radius: var(--r-face);
  background: var(--color-surface-hi);
}

.wait {
  color: var(--color-text-dim);
  text-align: center;
}
</style>
