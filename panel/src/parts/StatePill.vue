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
  border-radius: 99px;
  background: var(--card);
  color: var(--text-2);
  font-size: var(--small);
  font-weight: 560;
}

i {
  flex: none;
  width: 10px;
  height: 10px;
  border-radius: 50%;
  background: var(--text-3);
}

.good i {
  background: var(--mint);
}

.busy i {
  background: var(--honey);
  animation: blink 1.1s infinite alternate;
}

.bad i {
  background: var(--rose);
}

@keyframes blink {
  to {
    opacity: 0.25;
  }
}
</style>
