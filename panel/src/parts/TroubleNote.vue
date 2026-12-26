<script setup lang="ts">
import IconMark from './IconMark.vue'

defineProps<{ words: string }>()
</script>

<template>
  <div class="trouble" role="alert">
    <IconMark name="warning" />
    <p>{{ words }}</p>
    <div v-if="$slots.default" class="more"><slot /></div>
  </div>
</template>

<style scoped>
.trouble {
  display: grid;
  grid-template-columns: auto minmax(0, 1fr);
  gap: 4px 12px;
  align-items: start;
  padding: 14px 18px;
  border-radius: var(--r-2);
  background: var(--soft-danger);
}

svg {
  margin-top: 1px;
  color: var(--color-danger);
}

p {
  overflow-wrap: anywhere;
}

.more {
  display: flex;
  flex-wrap: wrap;
  grid-column: 2;
  gap: 8px;
  padding-top: 8px;
}
</style>
