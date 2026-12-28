<script setup lang="ts">
import { computed } from 'vue'
import { api } from '~/api.ts'
import FieldSheet from '~/fields/FieldSheet.vue'
import type { AvailableChoices, Draft, Tool } from '~/shapes.ts'
import { toolName } from './commands.ts'

const props = defineProps<{ tool: Tool; available: AvailableChoices; alsoFor: string[] }>()
const emit = defineEmits<{ close: []; changed: [] }>()

const owners = computed(() => (props.tool.onlyFor.length > 0 ? `Only ${props.tool.onlyFor.join(' and ')} can use it.` : 'Every agent can use it.'))
const care = computed(() => {
  if (props.tool.readsOnly) return 'It only looks, so nobody has to say yes.'
  return props.tool.asksFirst ? 'It changes something, so a careful agent asks first.' : 'It changes something, and the agent decides that by itself.'
})
const save = computed(() => (props.tool.settings.length === 0 ? undefined : (changes: Draft) => api.saveTool(props.tool.name, props.tool.isOn, changes)))
</script>

<template>
  <FieldSheet :title="toolName(tool.name)" :about="tool.about" :fields="tool.settings" :available="available" :save="save" @close="emit('close')" @changed="emit('changed')">
    <p class="note">{{ owners }} {{ care }}</p>
    <template v-if="alsoFor.length > 0 && tool.settings.length > 0" #more><p class="also">These settings also count for {{ alsoFor.join(' and ') }}.</p></template>
  </FieldSheet>
</template>

<style scoped>
.note {
  padding: 14px 18px;
  border-radius: var(--r-2);
  background: var(--color-surface-hi);
  color: var(--color-text-dim);
}

.also {
  color: var(--color-muted);
  font-size: var(--font-size-sm);
}
</style>
