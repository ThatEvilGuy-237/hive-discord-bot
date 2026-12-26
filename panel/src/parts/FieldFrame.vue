<script setup lang="ts">
defineProps<{ label: string; of: string; hint?: string }>()
</script>

<template>
  <div class="field">
    <div class="top">
      <label :for="of">{{ label }}</label>
      <slot name="aside" />
    </div>
    <slot />
    <p v-if="hint" :id="`${of}-hint`">{{ hint }}</p>
  </div>
</template>

<style scoped>
.field {
  display: grid;
  gap: 7px;
  min-width: 0;
}

.top {
  display: flex;
  flex-wrap: wrap;
  align-items: baseline;
  justify-content: space-between;
  gap: 0 14px;
}

label {
  font-weight: 620;
}

p {
  color: var(--color-text-dim);
  font-size: var(--font-size-sm);
}
</style>
