<script setup lang="ts">
import { computed, nextTick, ref, useId, useTemplateRef } from 'vue'
import FieldFrame from './FieldFrame.vue'

const props = withDefaults(
  defineProps<{
    label: string
    hint?: string
    type?: 'text' | 'password' | 'url'
    name?: string
    placeholder?: string
    autocomplete?: string
    maxlength?: number
    rows?: number
    required?: boolean
    autofocus?: boolean
  }>(),
  { type: 'text', autocomplete: 'off' },
)
const text = defineModel<string>({ required: true })

const id = useId()
const box = useTemplateRef<HTMLInputElement | HTMLTextAreaElement>('box')
const isShown = ref(false)
const kind = computed(() => (props.type === 'password' && isShown.value ? 'text' : props.type))
const shared = computed(() => ({
  id,
  name: props.name,
  placeholder: props.placeholder,
  autocomplete: props.autocomplete,
  maxlength: props.maxlength,
  required: props.required,
  autofocus: props.autofocus,
  'aria-describedby': props.hint ? `${id}-hint` : undefined,
}))

async function insert(words: string) {
  const field = box.value
  if (!field) return
  const from = field.selectionStart ?? text.value.length
  const to = field.selectionEnd ?? from
  text.value = text.value.slice(0, from) + words + text.value.slice(to)
  await nextTick()
  field.focus()
  field.setSelectionRange(from + words.length, from + words.length)
}

defineExpose({ insert })
</script>

<template>
  <FieldFrame :label="label" :of="id" :hint="hint">
    <template #aside><slot name="aside" /></template>
    <textarea v-if="rows" ref="box" v-model="text" v-bind="shared" class="box" :rows="rows" />
    <div v-else class="line">
      <input ref="box" v-model="text" v-bind="shared" class="box" :type="kind" :spellcheck="type === 'text' ? undefined : false" autocapitalize="off">
      <button v-if="type === 'password' && text" type="button" :aria-pressed="isShown" @click="isShown = !isShown">{{ isShown ? 'Hide' : 'Show' }}</button>
    </div>
    <slot />
  </FieldFrame>
</template>

<style scoped>
.line {
  position: relative;
}

.line:has(button) input {
  padding-right: 80px;
}

.line button {
  position: absolute;
  top: 4px;
  right: 4px;
  bottom: 4px;
  min-width: 68px;
  border: 0;
  border-radius: calc(var(--r-2) - 4px);
  background: none;
  color: var(--color-text-dim);
  font-size: var(--font-size-sm);
  font-weight: 620;
}

.line button:hover {
  background: var(--color-surface-hi);
}
</style>
