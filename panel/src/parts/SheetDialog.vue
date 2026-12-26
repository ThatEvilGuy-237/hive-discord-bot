<script setup lang="ts">
import { onMounted, useId, useTemplateRef } from 'vue'
import IconMark from './IconMark.vue'

defineProps<{ title: string }>()
const emit = defineEmits<{ close: [] }>()

const sheet = useTemplateRef('sheet')
const name = useId()

onMounted(() => sheet.value?.showModal())

const shut = () => sheet.value?.close()

defineExpose({ shut })
</script>

<template>
  <dialog ref="sheet" :aria-labelledby="name" closedby="closerequest" @close="emit('close')">
    <header>
      <h1 :id="name" tabindex="-1" autofocus>{{ title }}</h1>
      <button type="button" class="shut" @click="shut"><IconMark name="cross" /><span class="only-heard">Close</span></button>
    </header>
    <div class="inside"><slot /></div>
    <footer v-if="$slots.foot"><slot name="foot" /></footer>
  </dialog>
</template>

<style scoped>
dialog {
  width: min(600px, 100vw - 32px);
  max-width: none;
  max-height: min(860px, 100dvh - 40px);
  margin: auto;
  padding: 0;
  overflow-y: auto;
  overscroll-behavior: contain;
  border: 0;
  border-radius: var(--r-4);
  background: var(--color-surface);
  color: var(--color-fg);
  box-shadow: var(--shadow-2);
}

dialog[open] {
  animation: rise 260ms var(--ease);
}

dialog::backdrop {
  overflow: hidden;
  overscroll-behavior: contain;
  background: var(--color-scrim);
  animation: show 200ms;
}

header {
  position: sticky;
  z-index: 1;
  top: 0;
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 18px 14px 14px 24px;
  background: var(--color-surface);
}

h1 {
  flex: 1;
  min-width: 0;
  overflow-wrap: anywhere;
  outline: none;
  font-size: 1.45rem;
}

.shut {
  display: grid;
  flex: none;
  place-items: center;
  width: var(--tap);
  height: var(--tap);
  border: 0;
  border-radius: var(--r-pill);
  background: none;
  color: var(--color-text-dim);
}

.shut:hover {
  background: var(--color-surface-hi);
  color: var(--color-fg);
}

.inside {
  display: grid;
  gap: 24px;
  padding: 4px 24px 24px;
}

footer {
  position: sticky;
  z-index: 1;
  bottom: -1px;
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
  padding: 14px 24px 19px;
  background: var(--color-surface);
  box-shadow: 0 -10px 18px var(--color-surface);
}

@media (max-width: 699px) {
  dialog {
    width: 100vw;
    max-height: calc(100dvh - 28px);
    margin: auto 0 0;
    border-radius: var(--r-4) var(--r-4) 0 0;
  }

  header {
    padding: 14px 8px 10px 18px;
  }

  .inside {
    padding: 4px 18px calc(20px + env(safe-area-inset-bottom));
  }

  .inside:has(+ footer) {
    padding-bottom: 20px;
  }

  footer {
    padding: 12px 18px calc(15px + env(safe-area-inset-bottom));
  }
}

@keyframes rise {
  from {
    opacity: 0;
    translate: 0 40px;
  }
}

@keyframes show {
  from {
    opacity: 0;
  }
}
</style>
