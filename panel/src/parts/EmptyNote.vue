<script setup lang="ts">
defineProps<{ title: string; words?: string }>()
</script>

<template>
  <div class="empty">
    <svg viewBox="0 0 120 76" aria-hidden="true">
      <rect x="0" y="6" width="66" height="22" rx="11" />
      <rect class="mine" x="34" y="42" width="86" height="26" rx="13" />
      <path class="mine" d="M100 64l12 11-2-14z" />
      <circle cx="62" cy="55" r="3.200" /><circle cx="77" cy="55" r="3.200" /><circle cx="92" cy="55" r="3.200" />
    </svg>
    <h2>{{ title }}</h2>
    <p v-if="words">{{ words }}</p>
    <div v-if="$slots.default" class="do"><slot /></div>
  </div>
</template>

<style scoped>
.empty {
  display: grid;
  gap: 8px;
  justify-items: center;
  padding: 34px 20px 38px;
  border: 2px dashed var(--color-border);
  border-radius: var(--r-4);
  text-align: center;
}

svg {
  width: 120px;
  margin-bottom: 8px;
}

rect {
  fill: var(--bubble);
}

.mine {
  fill: var(--color-accent);
}

circle {
  fill: var(--color-on-accent);
}

p {
  max-width: 42ch;
  color: var(--color-text-dim);
  text-wrap: pretty;
}

.do {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
  justify-content: center;
  margin-top: 12px;
}
</style>
