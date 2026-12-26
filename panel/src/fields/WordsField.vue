<script setup lang="ts">
import { computed, useTemplateRef } from 'vue'
import TextField from '~/parts/TextField.vue'
import type { Field } from '~/shapes.ts'

const props = defineProps<{ field: Field }>()
const text = defineModel<string>({ required: true })
const box = useTemplateRef('box')
const LETTERS_IN_A_ROW = 38
const rows = computed(() => Math.max(props.field.lines, Math.ceil(text.value.length / LETTERS_IN_A_ROW), 1))

function onEnter(event: KeyboardEvent) {
  if (props.field.lines === 1 && !event.isComposing && event.target instanceof HTMLTextAreaElement) event.preventDefault()
}
</script>

<template>
  <TextField ref="box" v-model="text" :label="field.title" :hint="field.hint" :rows="rows" :maxlength="field.longest" :required="!field.mayBeEmpty" @keydown.enter="onEnter">
    <template #aside><slot name="aside" /></template>
    <div v-if="field.marks.length > 0" class="marks">
      <span>Put in:</span>
      <button v-for="mark in field.marks" :key="mark" type="button" @click="box?.insert(mark)">{{ mark }}</button>
    </div>
  </TextField>
</template>

<style scoped>
.marks {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 8px;
  color: var(--color-text-dim);
  font-size: var(--font-size-sm);
}

button {
  min-height: 40px;
  padding: 0 14px;
  border: 0;
  border-radius: var(--r-pill);
  background: var(--color-surface-hi);
  font-weight: 600;
}

button:hover {
  background: var(--color-border);
}
</style>
