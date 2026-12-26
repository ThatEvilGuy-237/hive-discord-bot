<script setup lang="ts">
import { computed } from 'vue'
import TextField from '~/parts/TextField.vue'
import type { Field, FieldValue } from '~/shapes.ts'

const props = defineProps<{ field: Field }>()
const value = defineModel<FieldValue>({ required: true, type: null })

const isKept = computed(() => props.field.value === true)
const isLeaving = computed(() => isKept.value && value.value === '')
const text = computed({
  get: () => (typeof value.value === 'string' ? value.value : ''),
  set: (now) => (value.value = now || isKept.value),
})
const placeholder = computed(() => (isLeaving.value ? 'It is taken out when you save.' : isKept.value ? 'It is there. Paste a new one to replace it.' : undefined))
const hint = computed(() => [props.field.hint, 'It stays on this machine, sealed. The panel never shows it again.'].filter(Boolean).join(' '))
</script>

<template>
  <TextField v-model="text" :label="field.title" :hint="hint" type="password" autocomplete="off" :placeholder="placeholder" :maxlength="field.longest">
    <template #aside><button v-if="isKept && typeof value !== 'string'" type="button" @click="value = ''">Take it out</button><button v-else-if="isLeaving" type="button" @click="value = true">Keep it</button></template>
  </TextField>
</template>

<style scoped>
button {
  min-height: 32px;
  margin-block: -4px;
  padding: 0;
  border: 0;
  background: none;
  color: var(--color-text-dim);
  font-size: var(--font-size-sm);
  text-decoration: underline;
  text-underline-offset: 3px;
}

button:hover {
  color: var(--color-fg);
}
</style>
