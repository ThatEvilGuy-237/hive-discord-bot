<script setup lang="ts">
import { computed, useId } from 'vue'
import FieldFrame from '~/parts/FieldFrame.vue'
import type { Field } from '~/shapes.ts'
import { rangeWords } from './fields.ts'

const props = defineProps<{ field: Field }>()
const number = defineModel<number | null>({ required: true })

const id = useId()
const isWhole = computed(() => props.field.kind === 'whole-number')
const range = computed(() => rangeWords(props.field))
const text = computed({
  get: () => number.value ?? '',
  set: (now: number | '') => (number.value = now === '' ? null : now),
})
</script>

<template>
  <FieldFrame :label="field.title" :of="id" :hint="field.hint">
    <template #aside><slot name="aside" /></template>
    <div class="line">
      <input :id="id" v-model="text" class="box" type="number" :inputmode="isWhole ? 'numeric' : 'decimal'" :min="field.least" :max="field.most" :step="isWhole ? 1 : 'any'" :required="!field.mayBeEmpty" :aria-describedby="`${id}-range ${id}-hint`">
      <span :id="`${id}-range`">{{ range }}</span>
    </div>
  </FieldFrame>
</template>

<style scoped>
.line {
  display: flex;
  align-items: center;
  gap: 14px;
  color: var(--text-2);
  font-size: var(--small);
}

.box {
  flex: none;
  width: 130px;
  color: var(--text);
  font-size: var(--body);
}
</style>
