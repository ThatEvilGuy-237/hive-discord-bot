<script setup lang="ts">
import { nextTick, useTemplateRef } from 'vue'
import FieldGroup from '~/parts/FieldGroup.vue'
import IconMark from '~/parts/IconMark.vue'
import PushButton from '~/parts/PushButton.vue'
import type { Field } from '~/shapes.ts'

const props = defineProps<{ field: Field }>()
const lines = defineModel<string[]>({ required: true })
const boxes = useTemplateRef<HTMLInputElement[]>('boxes')
const all = useTemplateRef('all')

const write = (at: number, text: string) => (lines.value = lines.value.map((one, number) => (number === at ? text : one)))

async function look(at: number) {
  await nextTick()
  const box = boxes.value?.[at]
  if (box) box.focus()
  else all.value?.querySelector<HTMLButtonElement>('.more')?.focus()
}

function add() {
  lines.value = [...lines.value, '']
  void look(lines.value.length)
}

function remove(at: number) {
  lines.value = lines.value.filter((_one, number) => number !== at)
  void look(Math.max(0, at - 1))
}

function onEnter(event: KeyboardEvent, at: number) {
  if (event.isComposing) return
  event.preventDefault()
  if (at === lines.value.length - 1) add()
  else void look(at + 1)
}
</script>

<template>
  <FieldGroup :label="field.title" :hint="field.hint">
    <div ref="all" class="all">
      <div v-for="(line, at) in lines" :key="at" class="line">
        <input ref="boxes" :value="line" class="box" type="text" autocomplete="off" enterkeyhint="next" :maxlength="field.longest" :aria-label="`${props.field.title}, number ${at + 1}`" @input="(event) => write(at, (event.target as HTMLInputElement).value)" @keydown.enter="(event) => onEnter(event, at)">
        <button type="button" class="out" @click="remove(at)"><IconMark name="cross" /><span class="only-heard">Take out {{ line || `number ${at + 1}` }}</span></button>
      </div>
      <PushButton class="more" icon="plus" @click="add">Add one</PushButton>
    </div>
    <template #aside><slot name="aside" /></template>
  </FieldGroup>
</template>

<style scoped>
.all {
  display: grid;
  gap: 8px;
  justify-items: start;
}

.line {
  display: flex;
  gap: 6px;
  width: 100%;
}

.out {
  display: grid;
  flex: none;
  place-items: center;
  width: 52px;
  height: 52px;
  border: 0;
  border-radius: var(--r-pill);
  background: none;
  color: var(--color-text-dim);
}

.out:hover {
  background: var(--color-surface-hi);
  color: var(--color-fg);
}
</style>
