<script setup lang="ts">
import { computed } from 'vue'
import AgentChoice from '~/agents/AgentChoice.vue'
import IconMark from '~/parts/IconMark.vue'
import SelectField from '~/parts/SelectField.vue'
import SwitchRow from '~/parts/SwitchRow.vue'
import type { ChannelsView } from '~/shapes.ts'
import { channelNamed, choicesIn, PRIVATE, type Draft } from './channel-draft.ts'
import WayChoice from './WayChoice.vue'

const props = defineProps<{ view: ChannelsView; isNew: boolean }>()
const draft = defineModel<Draft>({ required: true })

const groups = computed(() => choicesIn(props.view))
const isPrivate = computed(() => draft.value.id === PRIVATE)
const isClosed = computed(() => channelNamed(props.view, draft.value.id)?.isOpen === false)
</script>

<template>
  <SelectField v-if="isNew && !isPrivate" v-model="draft.id" label="Which channel?" :groups="groups" empty="Choose a channel" required />
  <p v-if="isClosed" class="kind"><IconMark name="lock" />This is a closed channel. What is said here stays here.</p>
  <AgentChoice v-model="draft.agent" :agents="view.agents" :question="isPrivate ? 'Who answers a private message?' : 'Who talks here?'" />
  <template v-if="!isPrivate">
    <WayChoice v-model="draft.way" />
    <SwitchRow v-if="draft.way === 'when-asked'" v-model="draft.listensAlong" title="Let it listen along" about="Then it knows what people talked about before they asked." />
    <p v-if="draft.way !== 'when-asked' || draft.listensAlong" class="kind"><IconMark name="ear" />It hears what is written here. Tell the people, and /about tells them too.</p>
  </template>
</template>

<style scoped>
.kind {
  display: flex;
  gap: 12px;
  color: var(--color-text-dim);
  font-size: var(--font-size-sm);
}

.kind svg {
  color: var(--color-ok);
}
</style>
