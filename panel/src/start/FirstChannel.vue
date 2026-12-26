<script setup lang="ts">
import { computed, ref } from 'vue'
import { api } from '~/api.ts'
import { bodyOf, draftOf } from '~/channels/channel-draft.ts'
import ChannelForm from '~/channels/ChannelForm.vue'
import ButtonRow from '~/parts/ButtonRow.vue'
import EmptyNote from '~/parts/EmptyNote.vue'
import PushButton from '~/parts/PushButton.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import { useWork } from '~/remote.ts'
import type { ChannelsView } from '~/shapes.ts'

const props = defineProps<{ view: ChannelsView }>()
const emit = defineEmits<{ done: [channel: string] }>()

const draft = ref(draftOf(null, '', props.view.agents))
const { isBusy, trouble, run } = useWork()
const isReady = computed(() => draft.value.id !== '' && draft.value.agent !== '')

async function save() {
  const saved = await run(() => api.saveChannel(draft.value.id, bodyOf(draft.value)))
  if (saved) emit('done', saved.name)
}
</script>

<template>
  <EmptyNote v-if="view.agents.length === 0" title="There is no agent yet" words="Make one first. A name and a task are enough.">
    <PushButton look="honey" icon="plus" to="/agents?make=1">Make an agent</PushButton>
  </EmptyNote>
  <form v-else @submit.prevent="save">
    <ChannelForm v-model="draft" :view="view" is-new />
    <TroubleNote v-if="trouble" :words="trouble" />
    <ButtonRow>
      <PushButton type="submit" look="honey" :busy="isBusy" :disabled="!isReady">Let it talk here</PushButton>
      <slot />
    </ButtonRow>
  </form>
</template>

<style scoped>
form {
  display: grid;
  gap: 26px;
}
</style>
