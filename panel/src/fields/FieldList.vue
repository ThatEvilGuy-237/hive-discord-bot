<script setup lang="ts">
import { computed } from 'vue'
import type { AvailableChoices, Draft, Field } from '~/shapes.ts'
import FieldControl from './FieldControl.vue'
import { sectionsOf } from './fields.ts'

const props = defineProps<{ fields: Field[]; available: AvailableChoices }>()
const draft = defineModel<Draft>({ required: true })
const sections = computed(() => sectionsOf(props.fields))
</script>

<template>
  <section v-for="section in sections" :key="section.title">
    <h2 v-if="section.title">{{ section.title }}</h2>
    <FieldControl v-for="field in section.fields" :key="field.name" :model-value="draft[field.name] ?? null" :field="field" :available="available" @update:model-value="(now) => (draft = { ...draft, [field.name]: now })" />
  </section>
</template>

<style scoped>
section {
  display: grid;
  gap: 22px;
}

section + section {
  margin-top: 6px;
  padding-top: 24px;
  border-top: 2px solid var(--color-surface-hi);
}

h2 {
  color: var(--color-fg);
}
</style>
