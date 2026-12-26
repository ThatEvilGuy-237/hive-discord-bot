<script setup lang="ts">
import { useTemplateRef } from 'vue'
import IconMark from './IconMark.vue'
import { squareOf } from './picture.ts'

const props = defineProps<{ label: string; side: number; busy?: boolean }>()
const emit = defineEmits<{ picked: [picture: Blob]; failed: [words: string] }>()

const field = useTemplateRef('field')

async function take() {
  const file = field.value?.files?.[0]
  if (!file) return
  try {
    emit('picked', await squareOf(file, props.side))
  } catch (problem) {
    emit('failed', (problem as Error).message)
  }
  if (field.value) field.value.value = ''
}
</script>

<template>
  <label class="picture" :class="{ busy }">
    <slot />
    <span class="mark"><IconMark name="picture" /></span>
    <span class="only-heard">{{ label }}</span>
    <input ref="field" type="file" accept="image/*" :disabled="busy" @change="take">
  </label>
</template>

<style scoped>
.picture {
  position: relative;
  display: inline-grid;
  flex: none;
  cursor: pointer;
}

.mark {
  position: absolute;
  right: -7px;
  bottom: -7px;
  display: grid;
  place-items: center;
  width: 34px;
  height: 34px;
  border: 3px solid var(--color-surface);
  border-radius: var(--r-pill);
  background: var(--color-surface-hi);
  color: var(--color-fg);
  font-size: 0.81rem;
}

.picture:hover .mark {
  background: var(--color-border);
}

.picture:has(:focus-visible) {
  border-radius: var(--r-face);
  outline: 3px solid var(--color-accent-text);
  outline-offset: 4px;
}

.busy {
  opacity: 0.5;
}

input {
  position: absolute;
  width: 1px;
  height: 1px;
  opacity: 0;
}
</style>
