<script setup lang="ts">
import { computed, ref, useId, watch } from 'vue'
import { api } from '~/api.ts'
import CardBox from '~/parts/CardBox.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import { useWork } from '~/remote.ts'
import type { SettingsView, WhoAnswers } from '~/shapes.ts'

const props = defineProps<{ settings: SettingsView }>()
const emit = defineEmits<{ changed: [settings: SettingsView] }>()

const CHOICES: { value: WhoAnswers; title: string }[] = [
  { value: 'the-asker', title: 'Who asked for it, and who looks after the server' },
  { value: 'everybody', title: 'Everybody in the channel' },
  { value: 'one-role', title: 'Only people with one role' },
]

const name = useId()
const who = ref<WhoAnswers>(props.settings.answers.who)
const role = ref(props.settings.answers.role ?? '')
const { trouble, run } = useWork()
const roles = computed(() => (props.settings.roles.length > 0 ? props.settings.roles : props.settings.answers.role ? [{ id: props.settings.answers.role, name: props.settings.answers.roleName ?? 'That role', serverName: '' }] : []))

watch([who, role], async ([now, one]) => {
  if (now === 'one-role' && !one) return
  const fresh = await run(() => api.changeAnswers(now, now === 'one-role' ? one : undefined))
  if (fresh) emit('changed', fresh)
})
</script>

<template>
  <CardBox title="Who may say yes?">
    <p>A careful agent asks before it changes something. These people can press the buttons.</p>
    <fieldset>
      <legend class="only-heard">Who may say yes?</legend>
      <label v-for="choice in CHOICES" :key="choice.value">
        <input v-model="who" type="radio" :name="name" :value="choice.value">
        <span>{{ choice.title }}</span>
      </label>
    </fieldset>
    <label v-if="who === 'one-role'" class="role">
      <span>Which role?</span>
      <select v-model="role">
        <option value="" disabled>Choose a role</option>
        <option v-for="one in roles" :key="one.id" :value="one.id">{{ one.name }}{{ one.serverName ? ` (${one.serverName})` : '' }}</option>
      </select>
    </label>
    <TroubleNote v-if="trouble" :words="trouble" />
  </CardBox>
</template>

<style scoped>
p {
  color: var(--text-2);
}

fieldset {
  display: grid;
  gap: 8px;
}

fieldset label {
  position: relative;
  display: flex;
  align-items: center;
  gap: 14px;
  min-height: 54px;
  padding: 10px 18px;
  border-radius: var(--round);
  background: var(--raised);
  cursor: pointer;
}

fieldset label:hover {
  background: var(--line);
}

fieldset label:has(:checked) {
  background: var(--soft-honey);
  box-shadow: inset 0 0 0 2.5px var(--honey);
}

input {
  flex: none;
  appearance: none;
  width: 24px;
  height: 24px;
  margin: 0;
  border: 2.5px solid var(--text-3);
  border-radius: 50%;
}

input:checked {
  border: 7px solid var(--honey);
}

.role {
  display: grid;
  gap: 7px;
  font-weight: 620;
}

select {
  min-height: 52px;
  padding: 0 14px;
  border: 2px solid var(--line);
  border-radius: var(--round);
  background: var(--field);
}
</style>
