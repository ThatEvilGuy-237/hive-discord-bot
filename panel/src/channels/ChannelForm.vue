<script setup lang="ts">
import { computed, useId } from 'vue'
import AgentChoice from '~/agents/AgentChoice.vue'
import IconMark from '~/parts/IconMark.vue'
import SwitchRow from '~/parts/SwitchRow.vue'
import type { ChannelsView } from '~/shapes.ts'
import { channelNamed, choicesIn, PRIVATE, type Draft } from './channel-draft.ts'
import WayChoice from './WayChoice.vue'

const props = defineProps<{ view: ChannelsView; isNew: boolean }>()
const draft = defineModel<Draft>({ required: true })

const id = useId()
const groups = computed(() => choicesIn(props.view))
const isPrivate = computed(() => draft.value.id === PRIVATE)
const isClosed = computed(() => channelNamed(props.view, draft.value.id)?.isOpen === false)
</script>

<template>
  <div v-if="isNew && !isPrivate" class="pick">
    <label :for="id">Which channel?</label>
    <select :id="id" v-model="draft.id" required>
      <option value="" disabled>Choose a channel</option>
      <optgroup v-for="group in groups" :key="group.title" :label="group.title">
        <option v-for="choice in group.choices" :key="choice.id" :value="choice.id" :disabled="choice.isBlocked">{{ choice.label }}</option>
      </optgroup>
    </select>
  </div>
  <p v-if="isClosed" class="kind"><IconMark name="lock" />This is a closed channel. What is said here stays here.</p>
  <AgentChoice v-model="draft.agent" :agents="view.agents" :question="isPrivate ? 'Who answers a private message?' : 'Who talks here?'" />
  <template v-if="!isPrivate">
    <WayChoice v-model="draft.way" />
    <SwitchRow v-if="draft.way === 'when-asked'" v-model="draft.listensAlong" title="Let it listen along" about="Then it knows what people talked about before they asked." />
    <p v-if="draft.way !== 'when-asked' || draft.listensAlong" class="kind"><IconMark name="ear" />It hears what is written here. Tell the people, and /about tells them too.</p>
  </template>
</template>

<style scoped>
.pick {
  display: grid;
  gap: 7px;
}

.pick label {
  font-weight: 620;
}

select {
  width: 100%;
  min-height: 52px;
  padding: 0 14px;
  border: 2px solid var(--line);
  border-radius: var(--round);
  background: var(--field);
}

.kind {
  display: flex;
  gap: 12px;
  color: var(--text-2);
  font-size: var(--small);
}

.kind svg {
  color: var(--mint);
}
</style>
