<script setup lang="ts">
import { computed } from 'vue'
import { api } from '~/api.ts'
import ButtonRow from '~/parts/ButtonRow.vue'
import FaceDot from '~/parts/FaceDot.vue'
import IconMark from '~/parts/IconMark.vue'
import PictureButton from '~/parts/PictureButton.vue'
import PushButton from '~/parts/PushButton.vue'
import { useWork } from '~/remote.ts'
import type { Agent } from '~/shapes.ts'
import { REMEMBERS } from '~/words.ts'

const props = defineProps<{ agent: Agent }>()
const emit = defineEmits<{ changed: [] }>()

const SIDE = 256
const { isBusy, trouble, run } = useWork()

const traits = computed(() => {
  const { remembers, knowsPeople, careful } = props.agent
  return [remembers ? REMEMBERS[remembers] : 'Remembers nothing', knowsPeople && 'Knows the people', careful && 'Asks first'].filter((one) => typeof one === 'string')
})
const places = computed(() => (props.agent.channels.length > 0 ? props.agent.channels.map((name) => (name.includes(' ') ? name : `#${name}`)).join(', ') : 'Nowhere yet'))

async function dress(picture: Blob) {
  await run(() => api.changeFace(props.agent.name, picture))
  emit('changed')
}
</script>

<template>
  <li>
    <div class="who">
      <PictureButton :label="`Choose a picture for ${agent.displayName}`" :side="SIDE" :busy="isBusy" @picked="dress" @failed="(words) => (trouble = words)">
        <FaceDot :name="agent.name" :title="agent.displayName" :picture="agent.picture" :size="68" />
      </PictureButton>
      <div class="words">
        <h2>{{ agent.displayName }}</h2>
        <p>{{ traits.join(' · ') }}</p>
      </div>
    </div>
    <p class="places"><IconMark name="bubble" /><span>{{ places }}</span></p>
    <p v-if="agent.problem" class="problem"><IconMark name="warning" /><span>{{ agent.problem }}</span></p>
    <p v-if="trouble" class="problem" role="alert"><IconMark name="warning" /><span>{{ trouble }}</span></p>
    <ButtonRow class="do">
      <PushButton v-if="!agent.problem" :to="`/channels?add=${agent.name}`" icon="plus">{{ agent.channels.length > 0 ? 'Another channel' : 'Give it a channel' }}</PushButton>
      <PushButton v-if="!agent.problem" look="quiet" :to="`/practice?agent=${agent.name}`" icon="bubble">Try it</PushButton>
      <PushButton v-if="agent.page" look="quiet" :href="agent.page" icon="open">In the Hive</PushButton>
    </ButtonRow>
  </li>
</template>

<style scoped>
li {
  display: grid;
  align-content: start;
  gap: 14px;
  min-width: 0;
  padding: 20px 20px 14px;
  border-radius: var(--round-l);
  background: var(--card);
}

.who {
  display: flex;
  align-items: center;
  gap: 20px;
}

.words {
  min-width: 0;
}

h2 {
  overflow-wrap: anywhere;
}

.words p {
  color: var(--text-2);
  font-size: var(--small);
}

.places,
.problem {
  display: flex;
  gap: 11px;
  min-width: 0;
  color: var(--text-2);
}

.places span {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.places svg {
  color: var(--text-3);
}

.problem {
  font-size: var(--small);
}

.problem svg {
  color: var(--rose);
}

.do {
  margin-top: auto;
}
</style>
