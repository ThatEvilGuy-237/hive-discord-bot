<script setup lang="ts">
import { isColour } from '@evil-ui/design'
import { ref, useId, watch } from 'vue'
import FieldFrame from '~/parts/FieldFrame.vue'

defineProps<{ label: string; hint?: string }>()
const colour = defineModel<string>({ required: true })

const id = useId()
const text = ref(colour.value)

function write(given: string) {
  const wish = given.trim().startsWith('#') ? given.trim() : `#${given.trim()}`
  if (isColour(wish)) colour.value = wish.toLowerCase()
}

watch(colour, (now) => (text.value = now))
</script>

<template>
  <FieldFrame :label="label" :of="id" :hint="hint">
    <div class="line">
      <input :id="id" type="color" :value="colour" :aria-describedby="hint ? `${id}-hint` : undefined" @input="(event) => (colour = (event.target as HTMLInputElement).value)">
      <input v-model="text" class="box" type="text" maxlength="7" autocomplete="off" autocapitalize="off" spellcheck="false" :aria-label="`${label}, as a number`" @input="write(text)" @blur="text = colour">
    </div>
  </FieldFrame>
</template>

<style scoped>
.line {
  display: flex;
  gap: 10px;
}

input[type="color"] {
  flex: none;
  appearance: none;
  width: 76px;
  height: auto;
  min-height: var(--tap);
  padding: 0;
  overflow: hidden;
  border: 2px solid var(--color-border);
  border-radius: var(--r-2);
  background: none;
  cursor: pointer;
}

input[type="color"]::-webkit-color-swatch-wrapper {
  padding: 0;
}

input[type="color"]::-webkit-color-swatch {
  border: 0;
  border-radius: 0;
}

input[type="color"]::-moz-color-swatch {
  border: 0;
}

.box {
  width: 130px;
  font-variant-numeric: tabular-nums;
}
</style>
