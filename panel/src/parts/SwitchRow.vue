<script setup lang="ts">
defineProps<{ title: string; about?: string; disabled?: boolean }>()
const isOn = defineModel<boolean>({ required: true })
</script>

<template>
  <label class="row" :class="{ disabled }">
    <span class="words">
      <span class="title">{{ title }}</span>
      <span v-if="about" class="about">{{ about }}</span>
    </span>
    <input v-model="isOn" type="checkbox" role="switch" :disabled="disabled">
  </label>
</template>

<style scoped>
.row {
  display: flex;
  align-items: center;
  gap: 16px;
  min-height: var(--tap);
  cursor: pointer;
}

.disabled {
  cursor: default;
}

.words {
  flex: 1;
  min-width: 0;
}

.title {
  display: block;
  font-weight: 620;
}

.about {
  display: block;
  color: var(--text-2);
  font-size: var(--small);
}

input {
  flex: none;
  appearance: none;
  position: relative;
  width: 56px;
  height: 34px;
  margin: 0;
  border-radius: 17px;
  background: var(--line);
  cursor: inherit;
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

input:checked {
  background: var(--mint);
}

input:checked::before {
  background: var(--ground);
  translate: 22px 0;
}

input:disabled {
  opacity: 0.6;
}
</style>
