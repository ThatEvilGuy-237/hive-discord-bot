<script setup lang="ts">
import PushButton from '~/parts/PushButton.vue'
import { useInstall } from './install.ts'
import { useNewVersion } from './new-version.ts'

const { isThere, isBusy, update } = useNewVersion()
const { asks, install, notNow } = useInstall()
</script>

<template>
  <aside v-if="isThere" class="note" aria-label="New version">
    <p>There is a new version.</p>
    <PushButton look="main" :busy="isBusy" @click="update">Update</PushButton>
  </aside>
  <aside v-else-if="asks" class="note" aria-label="Install the panel">
    <p>Keep the panel at hand?</p>
    <PushButton look="main" icon="install" @click="install">Install</PushButton>
    <PushButton look="quiet" @click="notNow">Not now</PushButton>
  </aside>
</template>

<style scoped>
.note {
  position: fixed;
  z-index: 2;
  right: 24px;
  bottom: 24px;
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 8px;
  max-width: 420px;
  padding: 12px 12px 12px 20px;
  border-radius: var(--r-4);
  background: var(--color-surface-hi);
  box-shadow: var(--shadow-2);
}

p {
  flex: 1;
  min-width: 11rem;
  font-weight: 620;
}

@media (max-width: 899px) {
  .note {
    right: 12px;
    bottom: calc(82px + env(safe-area-inset-bottom));
    left: 12px;
    max-width: none;
  }
}
</style>
