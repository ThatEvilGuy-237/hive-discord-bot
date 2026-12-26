<script setup lang="ts">
import { computed, ref } from 'vue'
import { api } from '~/api.ts'
import { hiveState } from '~/home/state.ts'
import ButtonRow from '~/parts/ButtonRow.vue'
import CardBox from '~/parts/CardBox.vue'
import PushButton from '~/parts/PushButton.vue'
import StatePill from '~/parts/StatePill.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import { useWork } from '~/remote.ts'
import type { SettingsView } from '~/shapes.ts'
import HiveForm from './HiveForm.vue'

const props = defineProps<{ settings: SettingsView }>()
const emit = defineEmits<{ changed: [settings: SettingsView] }>()

const { trouble, run } = useWork()
const isChanging = ref(false)
const state = computed(() => hiveState(props.settings.hive))

function connected(fresh: SettingsView) {
  isChanging.value = false
  emit('changed', fresh)
}

async function leave() {
  const fresh = await run(api.leaveHive)
  if (fresh) connected(fresh)
}
</script>

<template>
  <CardBox title="The Hive">
    <template #aside><StatePill v-if="settings.hiveAddress" :state="state.state">{{ settings.hive.host }}</StatePill></template>
    <TroubleNote v-if="settings.hive.problem ?? trouble" :words="(settings.hive.problem ?? trouble)!" />
    <template v-if="settings.hiveAddress && !isChanging">
      <p>Your agents live there, with what they remember.</p>
      <ButtonRow>
        <PushButton :href="settings.hiveAddress" icon="open">Open the Hive</PushButton>
        <PushButton look="quiet" @click="isChanging = true">Another key</PushButton>
        <PushButton look="quiet" @click="leave">Disconnect</PushButton>
      </ButtonRow>
    </template>
    <HiveForm v-else :address="settings.hiveAddress" button="Connect" @done="connected">
      <PushButton v-if="settings.hiveAddress" look="quiet" @click="isChanging = false">Keep the old one</PushButton>
    </HiveForm>
  </CardBox>
</template>

<style scoped>
p {
  color: var(--color-text-dim);
}
</style>
