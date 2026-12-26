<script setup lang="ts">
import { tokensOf, type Design } from '@evil-ui/design'
import { computed } from 'vue'

const props = defineProps<{ design: Design }>()
const colours = computed(() => tokensOf(props.design))
</script>

<template>
  <span class="scene" :style="colours" aria-hidden="true">
    <span class="card">
      <i class="person"><b /></i>
      <i class="person short"><b /></i>
      <i class="agent"><b /></i>
    </span>
    <span class="turn"><i /></span>
  </span>
</template>

<style scoped>
.scene {
  position: relative;
  display: grid;
  height: 118px;
  padding: 12px 12px 0;
  overflow: hidden;
  background: var(--color-bg);
}

.card {
  display: grid;
  align-content: start;
  gap: 6px;
  padding: 11px 11px 0;
  border-radius: calc(var(--r-4) * 0.7) calc(var(--r-4) * 0.7) 0 0;
  background: var(--color-surface);
}

i {
  display: grid;
  align-items: center;
  width: 62%;
  height: 20px;
  padding-inline: 8px;
  border-radius: calc(var(--r-3) * 0.5);
  background: var(--color-surface-hi);
}

b {
  height: 4px;
  border-radius: 2px;
  background: var(--color-text-dim);
}

.short {
  width: 38%;
}

.agent {
  justify-self: end;
  width: 66%;
  background: var(--color-accent);
}

.agent b {
  background: var(--color-on-accent);
}

.turn {
  position: absolute;
  top: 24px;
  right: 24px;
  width: 26px;
  height: 16px;
  padding: 3px;
  border-radius: var(--r-pill);
  background: var(--color-ok);
}

.turn i {
  width: 10px;
  height: 10px;
  margin-left: auto;
  padding: 0;
  border-radius: var(--r-pill);
  background: var(--color-bg);
}
</style>
