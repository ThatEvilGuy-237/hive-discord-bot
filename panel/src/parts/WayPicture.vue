<script setup lang="ts">
import type { SpeakWay } from '~/shapes.ts'

defineProps<{ way: SpeakWay }>()
</script>

<template>
  <svg viewBox="0 0 96 60" aria-hidden="true">
    <template v-if="way === 'when-asked'">
      <rect class="person" x="0" y="0" width="46" height="14" rx="7" />
      <rect class="person" x="0" y="19" width="62" height="14" rx="7" />
      <circle class="call" cx="8.500" cy="26" r="4" />
      <rect class="agent" x="40" y="42" width="56" height="16" rx="8" />
    </template>
    <template v-else-if="way === 'always'">
      <rect class="person" x="0" y="0" width="40" height="12" rx="6" />
      <rect class="agent" x="48" y="15" width="48" height="12" rx="6" />
      <rect class="person" x="0" y="31" width="52" height="12" rx="6" />
      <rect class="agent" x="40" y="46" width="56" height="12" rx="6" />
    </template>
    <template v-else>
      <rect class="person" x="0" y="0" width="52" height="11" rx="5.500" />
      <rect class="person" x="0" y="15" width="38" height="11" rx="5.500" />
      <circle class="pause" cx="7" cy="34" r="2.200" />
      <circle class="pause" cx="15" cy="34" r="2.200" />
      <circle class="pause" cx="23" cy="34" r="2.200" />
      <rect class="agent" x="34" y="42" width="62" height="16" rx="8" />
    </template>
  </svg>
</template>

<style scoped>
svg {
  flex: none;
  width: 96px;
  height: 60px;
}

.person {
  fill: var(--color-border-hi);
}

.agent,
.call {
  fill: var(--color-accent-text);
}

.pause {
  fill: var(--color-muted);
}
</style>
