<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { api } from '~/api.ts'
import CardBox from '~/parts/CardBox.vue'
import RadioList from '~/parts/RadioList.vue'
import SelectField from '~/parts/SelectField.vue'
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

const who = ref<WhoAnswers>(props.settings.answers.who)
const role = ref(props.settings.answers.role ?? '')
const { trouble, run } = useWork()
const roles = computed(() => {
  const { roles: known, answers } = props.settings
  if (known.length === 0 && answers.role) return [{ title: '', choices: [{ id: answers.role, label: answers.roleName ?? 'That role' }] }]
  return [...new Set(known.map((role) => role.serverName))].map((title) => ({ title, choices: known.filter((role) => role.serverName === title).map((role) => ({ id: role.id, label: role.name })) }))
})

watch([who, role], async ([now, chosen]) => {
  if (now === 'one-role' && !chosen) return
  const fresh = await run(() => api.changeAnswers(now, now === 'one-role' ? chosen : undefined))
  if (fresh) emit('changed', fresh)
})
</script>

<template>
  <CardBox title="Who may say yes?">
    <p>A careful agent asks before it changes something. These people can press the buttons.</p>
    <RadioList v-model="who" label="Who may say yes?" is-label-hidden :choices="CHOICES" />
    <SelectField v-if="who === 'one-role'" v-model="role" label="Which role?" :groups="roles" empty="Choose a role" required />
    <TroubleNote v-if="trouble" :words="trouble" />
  </CardBox>
</template>

<style scoped>
p {
  color: var(--color-text-dim);
}
</style>
