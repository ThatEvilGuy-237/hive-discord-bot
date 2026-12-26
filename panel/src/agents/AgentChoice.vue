<script setup lang="ts">
import { useId } from 'vue'
import FaceDot from '~/parts/FaceDot.vue'
import type { Agent } from '~/shapes.ts'
import { REMEMBERS } from '~/words.ts'

withDefaults(defineProps<{ agents: Agent[]; question?: string }>(), { question: 'Who talks here?' })
const chosen = defineModel<string>({ required: true })
const name = useId()
</script>

<template>
  <fieldset>
    <legend>{{ question }}</legend>
    <div class="all">
      <label v-for="agent in agents" :key="agent.name" :class="{ blocked: agent.problem }">
        <input v-model="chosen" type="radio" :name="name" :value="agent.name" :disabled="Boolean(agent.problem)">
        <FaceDot :name="agent.name" :title="agent.displayName" :picture="agent.picture" />
        <span class="words">
          <strong>{{ agent.displayName }}</strong>
          <span>{{ agent.problem ?? (agent.remembers ? REMEMBERS[agent.remembers] : 'Remembers nothing') }}</span>
        </span>
      </label>
    </div>
  </fieldset>
</template>

<style scoped>
legend {
  margin-bottom: 10px;
  font-weight: 620;
}

.all {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(min(100%, 235px), 1fr));
  gap: 10px;
}

label {
  position: relative;
  display: flex;
  align-items: center;
  gap: 14px;
  min-width: 0;
  padding: 12px 14px;
  border-radius: var(--r-3);
  background: var(--color-surface-hi);
  cursor: pointer;
  transition: background-color 140ms, box-shadow 140ms;
}

label:hover:not(.blocked) {
  background: var(--color-border);
}

label:has(:checked) {
  background: var(--color-accent-soft);
  box-shadow: inset 0 0 0 2.5px var(--color-accent-text);
}

label:has(:focus-visible) {
  outline: 3px solid var(--color-accent-text);
  outline-offset: 3px;
}

.blocked {
  grid-column: 1 / -1;
  background: none;
  box-shadow: inset 0 0 0 2px var(--color-surface-hi);
  cursor: default;
}

.blocked :deep(.face) {
  opacity: 0.45;
}

input {
  position: absolute;
  opacity: 0;
}

.words {
  min-width: 0;
}

strong {
  display: block;
  overflow: hidden;
  font-weight: 640;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.words span {
  display: block;
  color: var(--color-text-dim);
  font-size: var(--font-size-sm);
  line-height: 1.35;
}
</style>
