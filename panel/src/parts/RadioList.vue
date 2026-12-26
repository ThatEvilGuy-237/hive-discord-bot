<script setup lang="ts" generic="Value extends string">
import { useId } from 'vue'
import FieldGroup from './FieldGroup.vue'

defineProps<{ label: string; hint?: string; choices: { value: Value; title: string }[]; isLabelHidden?: boolean }>()
const chosen = defineModel<Value>({ required: true })
const name = useId()
</script>

<template>
  <FieldGroup :label="label" :hint="hint" :is-label-hidden="isLabelHidden">
    <label v-for="choice in choices" :key="choice.value">
      <input v-model="chosen" type="radio" :name="name" :value="choice.value">
      <span>{{ choice.title }}</span>
    </label>
  </FieldGroup>
</template>

<style scoped>
label {
  position: relative;
  display: flex;
  align-items: center;
  gap: 14px;
  min-height: 54px;
  padding: 10px 18px;
  border-radius: var(--round);
  background: var(--raised);
  cursor: pointer;
}

label:hover {
  background: var(--line);
}

label:has(:checked) {
  background: var(--soft-honey);
  box-shadow: inset 0 0 0 2.5px var(--honey);
}

input {
  flex: none;
  appearance: none;
  width: 24px;
  height: 24px;
  margin: 0;
  border: 2.5px solid var(--text-3);
  border-radius: 50%;
}

input:checked {
  border: 7px solid var(--honey);
}
</style>
