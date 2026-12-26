<script setup lang="ts">
defineProps<{ state: 'good' | 'busy' | 'bad' | 'off' }>()
</script>

<template>
  <span class="pill" :class="state"><i aria-hidden="true" /><slot /></span>
</template>

<style scoped>
.pill {
  display: inline-flex;
  align-items: center;
  gap: 9px;
  min-width: 0;
  padding: 6px 14px 6px 12px;
  border-radius: var(--r-pill);
  background: var(--color-surface);
  color: var(--color-text-dim);
  font-size: var(--font-size-sm);
  font-weight: 560;
}

i {
  flex: none;
  width: 10px;
  height: 10px;
  border-radius: 50%;
  background: var(--color-muted);
}

.good i {
  background: var(--color-ok);
}

.busy i {
  background: var(--color-accent-text);
  animation: blink 1.1s infinite alternate;
}

.bad i {
  background: var(--color-danger);
}

@keyframes blink {
  to {
    opacity: 0.25;
  }
}
</style>
