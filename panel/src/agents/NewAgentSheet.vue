<script setup lang="ts">
import { computed, ref, useId, useTemplateRef } from 'vue'
import { api } from '~/api.ts'
import PushButton from '~/parts/PushButton.vue'
import SheetDialog from '~/parts/SheetDialog.vue'
import SwitchRow from '~/parts/SwitchRow.vue'
import TextField from '~/parts/TextField.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import { useWork } from '~/remote.ts'
import type { Agent } from '~/shapes.ts'
import FaceChoice from './FaceChoice.vue'
import { emptyWish, IDEAS, WAYS_TO_REMEMBER, type Idea } from './ideas.ts'

const emit = defineEmits<{ close: []; made: [agent: Agent] }>()

const sheet = useTemplateRef('sheet')
const wish = ref(emptyWish())
const name = useId()
const { isBusy, trouble, run } = useWork()

const isReady = computed(() => wish.value.displayName.trim() !== '' && wish.value.instructions.trim() !== '')
const isTaken = (idea: Idea) => wish.value.instructions === idea.wish.instructions

async function make() {
  const agent = await run(() => api.makeAgent({ ...wish.value, displayName: wish.value.displayName.trim(), instructions: wish.value.instructions.trim() }))
  if (!agent) return
  emit('made', agent)
  sheet.value?.shut()
}
</script>

<template>
  <SheetDialog ref="sheet" title="Make an agent" @close="emit('close')">
    <form @submit.prevent="make">
      <div class="ideas">
        <p :id="`${name}-ideas`">Begin with an idea</p>
        <div role="group" :aria-labelledby="`${name}-ideas`">
          <button v-for="idea in IDEAS" :key="idea.title" type="button" :aria-pressed="isTaken(idea)" @click="wish = { ...idea.wish }">{{ idea.title }}</button>
        </div>
      </div>
      <TextField v-model="wish.displayName" label="What is it called?" :maxlength="80" required />
      <FaceChoice v-model="wish.face" />
      <TextField v-model="wish.instructions" label="What does it do, and how?" :rows="4" required />
      <fieldset class="like">
        <legend>What is it like?</legend>
        <label v-for="way in WAYS_TO_REMEMBER" :key="way.title">
          <input v-model="wish.remembers" type="radio" :name="name" :value="way.value">
          <strong>{{ way.title }}</strong>
          <span>{{ way.about }}</span>
        </label>
      </fieldset>
      <SwitchRow v-model="wish.knowsPeople" title="Get to know the people" about="It learns who everybody is from what they say. Each of them can take that back with /forget-me." />
      <SwitchRow v-model="wish.careful" title="Ask before it changes something" about="Then it shows two buttons, yes and no." />
      <TroubleNote v-if="trouble" :words="trouble" />
      <PushButton type="submit" look="main" :busy="isBusy" :disabled="!isReady">Make it</PushButton>
    </form>
  </SheetDialog>
</template>

<style scoped>
form {
  display: grid;
  grid-template-columns: minmax(0, 1fr);
  gap: 24px;
}

.ideas p,
legend {
  margin-bottom: 9px;
  font-weight: 620;
}

.ideas div {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}

.ideas button {
  min-height: 44px;
  padding: 0 17px;
  border: 0;
  border-radius: var(--r-pill);
  background: var(--color-surface-hi);
  font-weight: 560;
}

.ideas button:hover {
  background: var(--color-border);
}

.ideas button[aria-pressed="true"] {
  background: var(--color-accent);
  color: var(--color-on-accent);
}

.like {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 10px;
}

label:has([type="radio"]) {
  position: relative;
  display: grid;
  align-content: start;
  gap: 3px;
  padding: 14px 15px 15px;
  border-radius: var(--r-3);
  background: var(--color-surface-hi);
  cursor: pointer;
  transition: background-color 140ms, box-shadow 140ms;
}

label:has([type="radio"]):hover {
  background: var(--color-border);
}

label:has(:checked[type="radio"]) {
  background: var(--color-accent-soft);
  box-shadow: inset 0 0 0 2.5px var(--color-accent-text);
}

label:has([type="radio"]:focus-visible) {
  outline: 3px solid var(--color-accent-text);
  outline-offset: 3px;
}

[type="radio"] {
  position: absolute;
  opacity: 0;
}

label span {
  color: var(--color-text-dim);
  font-size: var(--font-size-sm);
  line-height: 1.4;
}

@media (max-width: 599px) {
  .like {
    grid-template-columns: minmax(0, 1fr);
  }
}
</style>
