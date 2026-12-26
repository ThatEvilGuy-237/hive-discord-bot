<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { api } from '~/api.ts'
import PushButton from '~/parts/PushButton.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import { useRemote, useWork } from '~/remote.ts'
import HiveForm from '~/settings/HiveForm.vue'
import TokenForm from '~/settings/TokenForm.vue'
import BareFrame from './BareFrame.vue'
import FirstChannel from './FirstChannel.vue'
import InviteStep from './InviteStep.vue'
import { stepsLeft, type Step } from './steps.ts'

const TITLES: Record<Step, { title: string; line: string }> = {
  hive: { title: 'Where do your agents live?', line: 'Your bot is only the mouth. The agents think and remember in the Hive.' },
  discord: { title: 'Your bot on Discord', line: 'It takes about three minutes, and you do it once.' },
  channel: { title: 'Where may it talk first?', line: 'You can change everything later.' },
}

const router = useRouter()
const isNew = useRoute().query.new !== undefined
const { value: settings, trouble, refresh } = useRemote('settings', api.settings, 'home')
const { value: channels, refresh: look } = useRemote('channels', api.channels, 'home')
const { run } = useWork()

const plan = ref<Step[] | null>(null)
const at = ref(0)
const before = isNew ? 1 : 0

const step = computed(() => plan.value?.[at.value])
const left = computed(() => (settings.value && channels.value ? stepsLeft(settings.value, channels.value) : null))
const isInvited = computed(() => (channels.value?.servers.length ?? 0) > 0)

function goOn() {
  at.value += 1
  if (plan.value && at.value >= plan.value.length) void router.replace('/')
}

async function again() {
  await run(async () => {
    await refresh()
    await look()
  })
}

watch(
  left,
  (now) => {
    if (!now) return
    plan.value ??= now
    if (plan.value.length === 0) void router.replace('/')
    else if (step.value && step.value !== 'channel' && !now.includes(step.value)) goOn()
  },
  { immediate: true },
)
</script>

<template>
  <BareFrame v-if="step" :key="step" :title="TITLES[step].title" :line="TITLES[step].line" :steps="(plan?.length ?? 0) + before" :step="at + 1 + before">
    <TroubleNote v-if="trouble" :words="trouble" />
    <HiveForm v-if="step === 'hive'" :address="settings?.hiveAddress" button="Connect" @done="again">
      <PushButton look="quiet" @click="goOn">Later</PushButton>
    </HiveForm>
    <template v-else-if="step === 'discord'">
      <InviteStep v-if="settings?.hasToken && settings.bot && channels" :settings="settings" :channels="channels" @again="again" />
      <TokenForm v-else button="Connect" @done="again">
        <PushButton look="quiet" @click="goOn">Later</PushButton>
      </TokenForm>
      <PushButton v-if="settings?.hasToken" look="quiet" @click="goOn">Later</PushButton>
    </template>
    <template v-else-if="channels">
      <FirstChannel v-if="isInvited" :view="channels" @done="(channel) => router.replace({ path: '/', query: { ready: channel } })">
        <PushButton look="quiet" to="/">Later</PushButton>
      </FirstChannel>
      <template v-else>
        <p>Your bot is on no server yet, so there is no channel to choose. The practice room works already.</p>
        <PushButton look="main" icon="bubble" to="/practice">To the practice room</PushButton>
        <PushButton look="quiet" to="/">Later</PushButton>
      </template>
    </template>
  </BareFrame>
  <BareFrame v-else-if="trouble" title="Hm" :line="trouble"><PushButton to="/">Home</PushButton></BareFrame>
</template>

<style scoped>
p {
  color: var(--color-text-dim);
}
</style>
