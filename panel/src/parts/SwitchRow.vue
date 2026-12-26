<script setup lang="ts">
import SwitchBox from './SwitchBox.vue'

defineProps<{ title: string; about?: string; disabled?: boolean }>()
const isOn = defineModel<boolean>({ required: true })
</script>

<template>
  <label class="row" :class="{ disabled }">
    <span class="words">
      <span class="title">{{ title }}</span>
      <span v-if="about" class="about">{{ about }}</span>
    </span>
    <SwitchBox v-model="isOn" :disabled="disabled" />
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
  color: var(--color-text-dim);
  font-size: var(--font-size-sm);
}
</style>
