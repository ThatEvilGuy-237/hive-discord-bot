<script setup lang="ts">
defineProps<{ label: string; hint?: string; isLabelHidden?: boolean }>()
</script>

<template>
  <fieldset>
    <legend :class="{ 'only-heard': isLabelHidden }">{{ label }}</legend>
    <div class="all">
      <slot />
      <p v-if="hint">{{ hint }}</p>
      <slot name="aside" />
    </div>
  </fieldset>
</template>

<style scoped>
legend {
  margin-bottom: 8px;
  font-weight: 620;
}

.all {
  display: grid;
  gap: 8px;
}

p {
  color: var(--color-text-dim);
  font-size: var(--font-size-sm);
}
</style>
