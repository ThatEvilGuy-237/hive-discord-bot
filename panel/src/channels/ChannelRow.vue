<script setup lang="ts">
import { computed } from 'vue'
import FaceDot from '~/parts/FaceDot.vue'
import TurnRow from '~/parts/TurnRow.vue'
import WayPicture from '~/parts/WayPicture.vue'
import type { Agent, Channel } from '~/shapes.ts'
import { wayWords } from '~/words.ts'

const props = defineProps<{ channel: Channel; agent?: Agent; isWithoutAgent: boolean }>()
const emit = defineEmits<{ open: []; turn: [isOn: boolean] }>()

const name = computed(() => (props.channel.isPrivate ? props.channel.name : `#${props.channel.name}`))
const problem = computed(() => {
  if (props.channel.isGone) return 'Your bot may not write here any more'
  return props.isWithoutAgent ? 'This agent is gone from the Hive' : null
})
const way = computed(() => {
  if (!props.channel.isOn) return 'Quiet for now'
  return props.channel.isPrivate ? 'Answers everything' : wayWords(props.channel.way)
})
</script>

<template>
  <TurnRow :title="name" :is-on="channel.isOn" @open="emit('open')" @turn="(isOn) => emit('turn', isOn)">
    <template #face><FaceDot :name="channel.agent" :title="agent?.displayName" :picture="agent?.picture" :size="50" /></template>
    <span>{{ agent?.displayName ?? channel.agent }}</span>
    <span v-if="problem" class="problem">{{ problem }}</span>
    <span v-else class="small">{{ way }}</span>
    <template #aside><WayPicture v-if="!channel.isPrivate" :way="channel.way" /></template>
  </TurnRow>
</template>
