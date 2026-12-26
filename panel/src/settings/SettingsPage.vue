<script setup lang="ts">
import { computed } from 'vue'
import { api } from '~/api.ts'
import CardBox from '~/parts/CardBox.vue'
import PageHead from '~/parts/PageHead.vue'
import SwitchRow from '~/parts/SwitchRow.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import { useRemote, useWork } from '~/remote.ts'
import AnswersCard from './AnswersCard.vue'
import BehaviourCard from './BehaviourCard.vue'
import DiscordCard from './DiscordCard.vue'
import HiveCard from './HiveCard.vue'
import LookCard from './LookCard.vue'
import PasswordCard from './PasswordCard.vue'

const { value: settings, trouble } = useRemote('settings', api.settings, 'home')
const { trouble: refused, run } = useWork()

const ownFaces = computed({
  get: () => settings.value?.ownFaces ?? false,
  set: (isOn) => void run(async () => (settings.value = await api.useFaces(isOn))),
})
</script>

<template>
  <div class="page">
    <PageHead title="Settings" />
    <TroubleNote v-if="trouble" :words="trouble" />
    <template v-if="settings">
      <DiscordCard :settings="settings" @changed="(fresh) => (settings = fresh)" />
      <HiveCard :settings="settings" @changed="(fresh) => (settings = fresh)" />
      <CardBox>
        <SwitchRow v-model="ownFaces" title="Every agent speaks with its own name and picture" about="Good when more than one agent talks on your server. It needs the right to manage webhooks." />
        <TroubleNote v-if="refused" :words="refused" />
      </CardBox>
      <AnswersCard :settings="settings" @changed="(fresh) => (settings = fresh)" />
      <BehaviourCard />
      <LookCard />
    </template>
    <PasswordCard />
  </div>
</template>

<style scoped>
.page {
  display: grid;
  gap: 16px;
  max-width: 720px;
}
</style>
