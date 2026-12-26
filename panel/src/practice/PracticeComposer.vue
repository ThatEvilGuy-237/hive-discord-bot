<script setup lang="ts">
import { computed, onMounted, ref, useId, useTemplateRef, watch } from 'vue'
import IconMark from '~/parts/IconMark.vue'
import type { SpeakWay } from '~/shapes.ts'
import { colourOf } from '~/words.ts'

const props = defineProps<{ people: string[]; agent: string; way: SpeakWay; busy: boolean; start?: string }>()
const emit = defineEmits<{ say: [person: string, text: string, isForTheAgent: boolean] }>()

const id = useId()
const who = ref(props.people[0] ?? '')
const text = ref(props.start ?? '')
const box = useTemplateRef('box')
const isForTheAgent = ref(props.way !== 'something-to-add')
const isCommand = computed(() => text.value.startsWith('/'))

function send() {
  const words = text.value.trim()
  if (!words || props.busy) return
  emit('say', who.value, words, props.way !== 'always' && isForTheAgent.value && !isCommand.value)
  text.value = ''
}

function onEnter(event: KeyboardEvent) {
  if (event.shiftKey) return
  event.preventDefault()
  if (event.isComposing || event.keyCode === 229) return
  send()
}

onMounted(() => {
  if (props.start) box.value?.focus()
})

watch(() => props.way, (way) => (isForTheAgent.value = way !== 'something-to-add'))
</script>

<template>
  <form @submit.prevent="send">
    <div class="who">
      <fieldset>
        <legend class="only-heard">Who speaks?</legend>
        <label v-for="person in people" :key="person" :style="{ '--colour': colourOf(person) }">
          <input v-model="who" type="radio" :name="id" :value="person">{{ person }}
        </label>
      </fieldset>
      <button v-if="way !== 'always'" type="button" class="to" :aria-pressed="isForTheAgent && !isCommand" :disabled="isCommand" @click="isForTheAgent = !isForTheAgent">@{{ agent }}</button>
    </div>
    <div class="line">
      <label :for="id" class="only-heard">What {{ who }} says</label>
      <textarea :id="id" ref="box" v-model="text" rows="1" maxlength="2000" enterkeyhint="send" :placeholder="isForTheAgent && way !== 'always' ? `Ask ${agent} something` : 'Say something'" @keydown.enter="onEnter" />
      <button type="submit" class="send" :disabled="!text.trim() || busy"><IconMark name="send" /><span class="only-heard">Send</span></button>
    </div>
  </form>
</template>

<style scoped>
form {
  display: grid;
  gap: 10px;
  padding: 12px;
  border-radius: 26px;
  background: var(--card);
  box-shadow: 0 -14px 30px var(--ground);
}

.who,
fieldset {
  display: flex;
  flex-wrap: wrap;
  gap: 6px;
}

.who {
  justify-content: space-between;
}

fieldset label,
.to {
  display: inline-flex;
  align-items: center;
  min-height: 44px;
  padding: 0 16px;
  border: 0;
  border-radius: 99px;
  background: var(--raised);
  color: var(--text-2);
  font-size: 15px;
  font-weight: 600;
  cursor: pointer;
}

fieldset label:hover,
.to:hover:not(:disabled) {
  background: var(--line);
}

fieldset label:has(:checked) {
  background: var(--colour);
  color: var(--on-face);
}

fieldset label:has(:focus-visible) {
  outline: 3px solid var(--honey-hi);
  outline-offset: 2px;
}

fieldset input {
  position: absolute;
  opacity: 0;
}

.to {
  max-width: 60%;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.to[aria-pressed="true"] {
  background: var(--honey);
  color: var(--on-honey);
}

.to:disabled {
  opacity: 0.4;
}

.line {
  display: flex;
  align-items: flex-end;
  gap: 8px;
}

textarea {
  field-sizing: content;
  flex: 1;
  min-width: 0;
  min-height: 52px;
  max-height: 8lh;
  padding: 13px 18px;
  border: 2px solid var(--line);
  border-radius: 20px;
  background: var(--field);
  resize: none;
}

textarea::placeholder {
  color: var(--text-3);
}

textarea:focus-visible {
  border-color: var(--honey);
  outline: none;
}

.send {
  display: grid;
  flex: none;
  place-items: center;
  width: 52px;
  height: 52px;
  border: 0;
  border-radius: 50%;
  background: var(--honey);
  color: var(--on-honey);
}

.send:disabled {
  background: var(--raised);
  color: var(--text-3);
  cursor: default;
}
</style>
