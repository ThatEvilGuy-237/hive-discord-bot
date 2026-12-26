<script setup lang="ts">
import type { Design } from '@evil-ui/design'
import { computed, onScopeDispose, ref, useId, useTemplateRef } from 'vue'
import CardBox from '~/parts/CardBox.vue'
import PushButton from '~/parts/PushButton.vue'
import { fileOf } from './names.ts'

const SHOWN = 2500
const props = defineProps<{ design: Design }>()
const id = useId()
const file = computed(() => fileOf(props.design))
const shown = useTemplateRef('shown')
const said = ref('')
let timer: ReturnType<typeof setTimeout> | undefined

async function copy() {
  clearTimeout(timer)
  try {
    await navigator.clipboard.writeText(file.value)
    said.value = 'Copied'
    timer = setTimeout(() => (said.value = ''), SHOWN)
  } catch {
    getSelection()?.selectAllChildren(shown.value!)
    said.value = 'Your browser does not allow it here. The text is marked now, so you can copy it yourself.'
  }
}

onScopeDispose(() => clearTimeout(timer))
</script>

<template>
  <CardBox title="Take it along">
    <p :id="id">Put this in the file <b>bot/design.json</b>, and every copy of your bot begins with this look.</p>
    <pre ref="shown" tabindex="0" :aria-labelledby="id">{{ file }}</pre>
    <div class="do">
      <PushButton icon="copy" @click="copy">Copy it</PushButton>
      <span role="status">{{ said }}</span>
    </div>
  </CardBox>
</template>

<style scoped>
p {
  color: var(--color-text-dim);
}

b {
  color: var(--color-fg);
  font-weight: 620;
}

pre {
  margin: 0;
  overflow-x: auto;
  padding: 16px 18px;
  border-radius: var(--r-2);
  background: var(--color-surface-mute);
  font: var(--font-size-sm) / 1.6 var(--font-mono);
}

.do {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 8px 16px;
}
</style>
