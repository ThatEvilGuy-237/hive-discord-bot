<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { api } from '~/api.ts'
import { discordState } from '~/home/state.ts'
import ButtonRow from '~/parts/ButtonRow.vue'
import CardBox from '~/parts/CardBox.vue'
import PictureButton from '~/parts/PictureButton.vue'
import PushButton from '~/parts/PushButton.vue'
import StatePill from '~/parts/StatePill.vue'
import TextField from '~/parts/TextField.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import { useWork } from '~/remote.ts'
import type { SettingsView } from '~/shapes.ts'
import TokenForm from './TokenForm.vue'

const SIDE = 512

const props = defineProps<{ settings: SettingsView }>()
const emit = defineEmits<{ changed: [settings: SettingsView] }>()

const { isBusy, trouble, run } = useWork()
const name = ref('')
const isChanging = ref(false)
const picked = ref<string | null>(null)

const bot = computed(() => props.settings.bot)
const state = computed(() => discordState({ status: props.settings.discord.status, servers: 1 }))
const isOn = computed(() => props.settings.discord.status === 'on')
const isRenamed = computed(() => name.value.trim() !== '' && name.value.trim() !== bot.value?.name)

watch(bot, (now) => (name.value = now?.name ?? ''), { immediate: true })

async function change(work: () => Promise<SettingsView>) {
  const fresh = await run(work)
  if (!fresh) return false
  emit('changed', fresh)
  isChanging.value = false
  return true
}

async function dress(picture: Blob) {
  if (await change(() => api.changePicture(picture))) picked.value = URL.createObjectURL(picture)
}

function connected(fresh: SettingsView) {
  isChanging.value = false
  emit('changed', fresh)
}
</script>

<template>
  <CardBox title="Discord">
    <template #aside><StatePill v-if="settings.hasToken" :state="state.state">{{ state.words }}</StatePill></template>
    <TroubleNote v-if="settings.discord.problem" :words="settings.discord.problem">
      <PushButton v-if="bot" :href="bot.settingsLink" icon="open">Open its page</PushButton>
      <PushButton icon="again" :busy="isBusy" @click="change(api.connectAgain)">Connect again</PushButton>
    </TroubleNote>
    <template v-if="settings.hasToken && !isChanging">
      <form v-if="bot" class="look" @submit.prevent="change(() => api.changeName(name.trim()))">
        <PictureButton label="Choose a picture for your bot" :side="SIDE" :busy="isBusy || !isOn" @picked="dress" @failed="(words) => (trouble = words)">
          <img :src="picked ?? bot.pictureUrl" alt="" width="68" height="68">
        </PictureButton>
        <TextField v-model="name" label="Its name on Discord" :maxlength="32" />
        <PushButton v-if="isRenamed" type="submit" look="main" :busy="isBusy">Save</PushButton>
      </form>
      <TroubleNote v-if="trouble" :words="trouble" />
      <ButtonRow>
        <PushButton v-if="bot" :href="bot.inviteLink" icon="plus">Add it to a server</PushButton>
        <PushButton look="quiet" @click="isChanging = true">Another token</PushButton>
        <PushButton look="quiet" @click="change(api.leaveDiscord)">Disconnect</PushButton>
      </ButtonRow>
    </template>
    <TokenForm v-else button="Connect" @done="connected">
      <PushButton v-if="settings.hasToken" look="quiet" @click="isChanging = false">Keep the old one</PushButton>
    </TokenForm>
  </CardBox>
</template>

<style scoped>
.look {
  display: flex;
  flex-wrap: wrap;
  align-items: flex-end;
  gap: 16px 24px;
}

.look :deep(.field) {
  flex: 1 1 220px;
}

img {
  border-radius: var(--r-face);
  background: var(--color-surface-hi);
  object-fit: cover;
}
</style>
