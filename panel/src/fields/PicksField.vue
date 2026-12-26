<script setup lang="ts">
import { computed, ref } from 'vue'
import ChoiceOptions from '~/parts/ChoiceOptions.vue'
import FieldGroup from '~/parts/FieldGroup.vue'
import IconMark from '~/parts/IconMark.vue'
import type { ChoiceGroup } from '~/parts/picks.ts'

const props = defineProps<{ label: string; hint?: string; groups: ChoiceGroup[]; kind: string; none?: string }>()
const chosen = defineModel<string[]>({ required: true })

const next = ref('')
const all = computed(() => props.groups.flatMap((group) => group.choices))
const picked = computed(() => chosen.value.map((one) => all.value.find((choice) => choice.id === one) ?? { id: one, label: one }))
const left = computed(() => props.groups.map((group) => ({ ...group, choices: group.choices.filter((one) => !chosen.value.includes(one.id)) })).filter((group) => group.choices.length > 0))

function take() {
  if (next.value) chosen.value = [...chosen.value, next.value]
  next.value = ''
}
</script>

<template>
  <FieldGroup :label="label" :hint="hint">
    <ul v-if="picked.length > 0">
      <li v-for="one in picked" :key="one.id">
        {{ one.label }}
        <button type="button" @click="chosen = chosen.filter((other) => other !== one.id)"><IconMark name="cross" /><span class="only-heard">Take out {{ one.label }}</span></button>
      </li>
    </ul>
    <select v-if="left.length > 0" v-model="next" class="box" :aria-label="`Add a ${kind}`" @change="take">
      <option value="">{{ picked.length > 0 ? `Add another ${kind}` : (none ?? `Choose a ${kind}`) }}</option>
      <ChoiceOptions :groups="left" />
    </select>
    <p v-else-if="picked.length === 0" class="empty">{{ kind === 'agent' ? 'There is no agent yet. Make one first.' : 'There is nothing to choose from yet. Connect your bot to Discord first.' }}</p>
    <template #aside><slot name="aside" /></template>
  </FieldGroup>
</template>

<style scoped>
ul {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}

li {
  display: inline-flex;
  align-items: center;
  max-width: 100%;
  padding: 2px 2px 2px 16px;
  line-height: 1.3;
  overflow-wrap: anywhere;
  border-radius: 24px;
  background: var(--raised);
  font-weight: 600;
}

button {
  display: grid;
  flex: none;
  place-items: center;
  width: var(--tap);
  height: var(--tap);
  border: 0;
  border-radius: 50%;
  background: none;
  color: var(--text-2);
}

button:hover {
  background: var(--line);
  color: var(--text);
}

button svg {
  width: 18px;
  height: 18px;
}

.empty {
  color: var(--text-2);
}
</style>
