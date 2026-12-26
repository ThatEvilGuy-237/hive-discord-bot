<script setup lang="ts">
defineProps<{ label?: string; disabled?: boolean }>()
const isOn = defineModel<boolean>({ required: true })
</script>

<template>
  <input v-model="isOn" type="checkbox" role="switch" :aria-label="label" :disabled="disabled">
</template>

<style scoped>
input {
  flex: none;
  appearance: none;
  position: relative;
  width: 56px;
  height: 34px;
  margin: 0;
  border-radius: 17px;
  background: var(--line);
  cursor: pointer;
  transition: background-color 160ms;
}

input::before {
  content: "";
  position: absolute;
  top: 5px;
  left: 5px;
  width: 24px;
  height: 24px;
  border-radius: 50%;
  background: var(--text);
  transition: translate 200ms var(--ease);
}

input::after {
  content: "";
  position: absolute;
  inset: -8px;
}

input:checked {
  background: var(--mint);
}

input:checked::before {
  background: var(--ground);
  translate: 22px 0;
}

input:disabled {
  opacity: 0.6;
  cursor: default;
}
</style>
