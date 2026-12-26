<script setup lang="ts">
import { computed, nextTick, ref, useTemplateRef } from 'vue'
import FaceDot from '~/parts/FaceDot.vue'
import MarkedText from '~/parts/MarkedText.vue'
import PushButton from '~/parts/PushButton.vue'
import TextField from '~/parts/TextField.vue'
import type { Agent, PracticeLine } from '~/shapes.ts'

const props = defineProps<{ line: PracticeLine; agent?: Agent }>()
const emit = defineEmits<{ answer: [isYes: boolean, words?: string] }>()

const own = ref('')
const isOwn = ref(false)
const isCommand = computed(() => props.line.name.startsWith('/'))
const name = computed(() => (props.line.isAgent && !isCommand.value ? (props.agent?.displayName ?? props.line.name) : props.line.name))
const question = computed(() => props.line.question)
const form = useTemplateRef('form')
const isOpen = computed(() => question.value !== undefined && question.value.outcome === undefined)

async function openOwn() {
  isOwn.value = true
  await nextTick()
  form.value?.scrollIntoView({ block: 'center', behavior: 'smooth' })
  form.value?.querySelector('input')?.focus({ preventScroll: true })
}

function sendOwn() {
  if (own.value.trim()) emit('answer', false, own.value.trim())
}
</script>

<template>
  <li :class="{ agent: line.isAgent, command: isCommand }">
    <FaceDot v-if="!isCommand" :name="line.isAgent ? (agent?.name ?? line.name) : line.name" :title="name" :picture="line.isAgent ? agent?.picture : undefined" :size="36" />
    <div class="said">
      <p class="name">{{ name }}<span v-if="line.isOnlyForYou"> · only you would see this</span></p>
      <div class="bubble">
        <MarkedText :text="line.text" />
        <template v-if="isOpen && question">
          <div class="answers">
            <template v-if="question.isYesOrNo">
              <PushButton icon="check" @click="emit('answer', true)">Yes, do it</PushButton>
              <PushButton icon="cross" @click="emit('answer', false)">No</PushButton>
            </template>
            <template v-else>
              <PushButton v-for="choice in question.choices" :key="choice" @click="emit('answer', false, choice)">{{ choice }}</PushButton>
              <PushButton v-if="!isOwn" @click="openOwn">{{ question.choices.length > 0 ? 'Something else' : 'Answer' }}</PushButton>
            </template>
          </div>
          <form v-if="isOwn" ref="form" @submit.prevent="sendOwn">
            <TextField v-model="own" label="Your answer" />
            <PushButton type="submit" :disabled="!own.trim()">Send</PushButton>
          </form>
        </template>
      </div>
      <p v-if="question?.outcome" class="outcome">{{ question.outcome }}</p>
    </div>
  </li>
</template>

<style scoped>
li {
  display: flex;
  align-items: flex-end;
  gap: 10px;
  max-width: min(86%, 640px);
  animation: pop 240ms var(--ease);
}

.agent {
  flex-direction: row-reverse;
  align-self: flex-end;
}

.command {
  align-self: center;
  max-width: min(100%, 560px);
}

.said {
  display: grid;
  gap: 4px;
  min-width: 0;
}

.name {
  padding-inline: 14px;
  color: var(--color-muted);
  font-size: var(--font-size-sm);
}

.agent .name {
  text-align: right;
}

.command .name {
  text-align: center;
}

.bubble {
  display: grid;
  gap: 12px;
  width: fit-content;
  max-width: 100%;
  padding: 11px 17px;
  border-radius: var(--r-3) var(--r-3) var(--r-3) var(--r-tail);
  background: var(--bubble);
}

.agent .bubble {
  justify-self: end;
  border-radius: var(--r-3) var(--r-3) var(--r-tail);
  background: var(--color-accent);
  color: var(--color-on-accent);
}

.command .bubble {
  justify-self: center;
  border-radius: var(--r-3);
  background: none;
  box-shadow: inset 0 0 0 2px var(--color-border);
  color: var(--color-fg);
}

.answers {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  padding-bottom: 4px;
}

.answers :deep(.push),
form :deep(.push) {
  background: var(--color-on-accent);
  color: var(--color-accent-hi);
}

form {
  display: grid;
  gap: 8px;
  color: var(--color-on-accent);
}

form :deep(input) {
  color: var(--color-fg);
}

.outcome {
  padding-inline: 14px;
  color: var(--color-text-dim);
  font-size: var(--font-size-sm);
  text-align: right;
}

@keyframes pop {
  from {
    opacity: 0;
    scale: 0.94;
    translate: 0 10px;
  }
}
</style>
