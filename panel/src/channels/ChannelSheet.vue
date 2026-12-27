<script setup lang="ts">
import { computed, ref, useTemplateRef } from 'vue'
import { api } from '~/api.ts'
import EmptyNote from '~/parts/EmptyNote.vue'
import PushButton from '~/parts/PushButton.vue'
import SheetDialog from '~/parts/SheetDialog.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import { useWork } from '~/remote.ts'
import type { Channel, ChannelsView } from '~/shapes.ts'
import { bodyOf, draftOf, PRIVATE } from './channel-draft.ts'
import ChannelForm from './ChannelForm.vue'

const props = defineProps<{ view: ChannelsView; channel: Channel | null; id?: string; wanted?: string }>()
const emit = defineEmits<{ close: []; changed: [] }>()

const sheet = useTemplateRef('sheet')
const draft = ref(draftOf(props.channel, props.id ?? '', props.view.agents, props.wanted))
const asksAgain = ref(false)
const { isBusy, trouble, run } = useWork()

const title = computed(() => (props.id === PRIVATE ? 'Private messages' : props.channel ? `#${props.channel.name}` : 'Add a channel'))
const isReady = computed(() => draft.value.id !== '' && draft.value.agent !== '')

async function finish(work: () => Promise<unknown>) {
  const isDone = await run(async () => {
    await work()
    return true
  })
  if (!isDone) return
  emit('changed')
  sheet.value?.shut()
}

const save = () => finish(() => api.saveChannel(draft.value.id, bodyOf(draft.value)))
const remove = () => finish(() => api.removeChannel(draft.value.id))
</script>

<template>
  <SheetDialog ref="sheet" :title="title" @close="emit('close')">
    <EmptyNote v-if="view.agents.length === 0" title="There is no agent yet" words="Make one first. A name and a task are enough.">
      <PushButton look="main" icon="plus" to="/agents?make=1">Make an agent</PushButton>
    </EmptyNote>
    <form v-else @submit.prevent="save">
      <ChannelForm v-model="draft" :view="view" :is-new="channel === null" />
      <TroubleNote v-if="trouble" :words="trouble" />
      <div v-if="asksAgain" class="buttons">
        <p>It will not talk here any more.</p>
        <PushButton look="danger" :busy="isBusy" @click="remove">Yes, take it out</PushButton>
        <PushButton look="quiet" @click="asksAgain = false">No</PushButton>
      </div>
      <div v-else class="buttons">
        <PushButton type="submit" look="main" :busy="isBusy" :disabled="!isReady">{{ channel ? 'Save' : 'Let it talk here' }}</PushButton>
        <PushButton v-if="channel" look="quiet" icon="trash" @click="asksAgain = true">Take it out</PushButton>
      </div>
    </form>
  </SheetDialog>
</template>

<style scoped>
form {
  display: grid;
  gap: 26px;
}

.buttons {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 10px;
}

.buttons p {
  flex: 1 1 100%;
  font-weight: 620;
}
</style>
