<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { api } from '~/api.ts'
import CardBox from '~/parts/CardBox.vue'
import RadioList from '~/parts/RadioList.vue'
import SelectField from '~/parts/SelectField.vue'
import SwitchRow from '~/parts/SwitchRow.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import { useWork } from '~/remote.ts'
import type { SettingsView, WhoAnswers } from '~/shapes.ts'

const props = defineProps<{ settings: SettingsView }>()
const emit = defineEmits<{ changed: [settings: SettingsView] }>()

const WITH_BUTTONS = 'A careful agent shows two buttons, yes and no. You choose in the Hive which agent is careful.'
const BY_ITSELF = 'The agent decides by itself, without buttons. Only a tool that it has from the Hive can still ask.'
const CHOICES: { value: WhoAnswers; title: string }[] = [
  { value: 'the-asker', title: 'Who asked for it, and who looks after the server' },
  { value: 'everybody', title: 'Everybody in the channel' },
  { value: 'one-role', title: 'Only people with one role' },
]

const asksFirst = computed({
  get: () => props.settings.asksFirst,
  set: (isOn) => void save(() => api.changeAsking(isOn)),
})
const who = ref<WhoAnswers>(props.settings.answers.who)
const role = ref(props.settings.answers.role ?? '')
const { trouble, run } = useWork()
const roles = computed(() => {
  const { roles: known, answers } = props.settings
  if (known.length === 0 && answers.role) return [{ title: '', choices: [{ id: answers.role, label: answers.roleName ?? 'That role' }] }]
  return [...new Set(known.map((role) => role.serverName))].map((title) => ({ title, choices: known.filter((role) => role.serverName === title).map((role) => ({ id: role.id, label: role.name })) }))
})

async function save(change: () => Promise<SettingsView>) {
  const fresh = await run(change)
  if (fresh) emit('changed', fresh)
}

watch([who, role], ([now, chosen]) => {
  if (now === 'one-role' && !chosen) return
  void save(() => api.changeAnswers(now, now === 'one-role' ? chosen : undefined))
})
</script>

<template>
  <CardBox title="Before it changes something">
    <SwitchRow v-model="asksFirst" title="Ask for a yes first" :about="asksFirst ? WITH_BUTTONS : BY_ITSELF" />
    <template v-if="asksFirst">
      <RadioList v-model="who" label="Who may say yes?" :choices="CHOICES" />
      <SelectField v-if="who === 'one-role'" v-model="role" label="Which role?" :groups="roles" empty="Choose a role" required />
    </template>
    <TroubleNote v-if="trouble" :words="trouble" />
  </CardBox>
</template>
