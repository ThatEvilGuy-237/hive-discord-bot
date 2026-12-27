<script setup lang="ts">
import { computed, ref } from 'vue'
import { api } from '~/api.ts'
import FieldSheet from '~/fields/FieldSheet.vue'
import { changedIn } from '~/fields/fields.ts'
import CardBox from '~/parts/CardBox.vue'
import IconMark from '~/parts/IconMark.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import { useRemote } from '~/remote.ts'
import type { SettingsCard } from '~/shapes.ts'
import { counted } from '~/words.ts'

const { value: view, trouble, refresh } = useRemote('settings-forms', api.settingsForms, 'home')
const openName = ref<string | null>(null)
const opened = computed(() => view.value?.all.find((card) => card.name === openName.value))

function lineOf(card: SettingsCard) {
  const changed = changedIn(card.settings)
  return `${counted(card.settings.length, 'setting')}${changed > 0 ? `, ${changed} changed` : ''}`
}
</script>

<template>
  <CardBox title="How it behaves">
    <TroubleNote v-if="trouble" :words="trouble" />
    <ul v-if="view">
      <li v-for="card in view.all" :key="card.name">
        <button type="button" @click="openName = card.name">
          <span class="words">
            <strong>{{ card.title }}</strong>
            <span>{{ lineOf(card) }}</span>
          </span>
          <IconMark name="next" />
        </button>
      </li>
    </ul>
    <FieldSheet v-if="view && opened" :key="opened.name" :title="opened.title" :fields="opened.settings" :available="view" :save="(changes) => api.saveSettingsForm(opened!.name, changes)" @close="openName = null" @changed="refresh" />
  </CardBox>
</template>

<style scoped>
ul {
  display: grid;
  gap: 8px;
}

button {
  display: flex;
  align-items: center;
  gap: 14px;
  width: 100%;
  min-height: 64px;
  padding: 10px 16px 10px 18px;
  border: 0;
  border-radius: var(--r-2);
  background: var(--color-surface-hi);
  text-align: left;
}

button:hover {
  background: var(--color-border);
}

.words {
  display: grid;
  flex: 1;
  min-width: 0;
}

strong {
  font-weight: 620;
}

.words span,
svg {
  color: var(--color-text-dim);
}

.words span {
  font-size: var(--font-size-sm);
}
</style>
