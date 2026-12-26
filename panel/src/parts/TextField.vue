<script setup lang="ts">
import { computed, ref, useId } from 'vue'

const props = withDefaults(
  defineProps<{ label: string; hint?: string; type?: 'text' | 'password' | 'url'; name?: string; placeholder?: string; autocomplete?: string; maxlength?: number; long?: boolean; required?: boolean; autofocus?: boolean }>(),
  { type: 'text', autocomplete: 'off' },
)
const text = defineModel<string>({ required: true })

const id = useId()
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
</script>

<template>
  <div class="field">
    <label :for="id">{{ label }}</label>
    <textarea v-if="long" v-model="text" v-bind="shared" rows="4" />
    <div v-else class="line">
      <input v-model="text" v-bind="shared" :type="kind" :spellcheck="type === 'text' ? undefined : false" autocapitalize="off">
      <button v-if="type === 'password' && text" type="button" :aria-pressed="isShown" @click="isShown = !isShown">{{ isShown ? 'Hide' : 'Show' }}</button>
    </div>
    <p v-if="hint" :id="`${id}-hint`" class="hint">{{ hint }}</p>
  </div>
</template>

<style scoped>
.field {
  display: grid;
  gap: 7px;
  min-width: 0;
}

label {
  font-weight: 620;
}

.line {
  position: relative;
}

input,
textarea {
  display: block;
  width: 100%;
  min-height: 52px;
  padding: 13px 16px;
  border: 2px solid var(--line);
  border-radius: var(--round);
  background: var(--field);
}

.line:has(button) input {
  padding-right: 80px;
}

textarea {
  field-sizing: content;
  height: auto;
  max-height: 14lh;
  resize: vertical;
}

input::placeholder,
textarea::placeholder {
  color: var(--text-3);
}

input:focus-visible,
textarea:focus-visible {
  border-color: var(--honey);
  outline: 3px solid var(--soft-honey);
  outline-offset: 0;
}

.line button {
  position: absolute;
  top: 4px;
  right: 4px;
  bottom: 4px;
  min-width: 68px;
  border: 0;
  border-radius: 12px;
  background: none;
  color: var(--text-2);
  font-size: var(--small);
  font-weight: 620;
}

.line button:hover {
  background: var(--raised);
}

.hint {
  color: var(--text-2);
  font-size: var(--small);
}
</style>
