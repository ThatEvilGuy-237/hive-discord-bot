<script setup lang="ts">
import { computed } from 'vue'
import { picksOf } from '~/fields/fields.ts'
import PicksField from '~/fields/PicksField.vue'
import RadioList from '~/parts/RadioList.vue'
import SelectField from '~/parts/SelectField.vue'
import type { AvailableChoices, Command } from '~/shapes.ts'
import { WHO, type Rule } from './commands.ts'

const props = defineProps<{ command: Command; available: AvailableChoices }>()
const rule = defineModel<Rule>({ required: true })

const roles = computed(() => picksOf('role', props.command.role ?? null, props.available))
const channels = computed(() => picksOf('channel', props.command.onlyIn, props.available))
const part = <Name extends keyof Rule>(name: Name) => computed({ get: () => rule.value[name], set: (now) => (rule.value = { ...rule.value, [name]: now }) })
const who = part('who')
const role = part('role')
const onlyIn = part('onlyIn')
</script>

<template>
  <section>
    <RadioList v-model="who" label="Who may use it?" :choices="WHO" />
    <SelectField v-if="who === 'one-role'" v-model="role" label="Which role?" :groups="roles" empty="Choose a role" :hint="roles.length > 0 ? 'Who looks after the server may always use it.' : 'Connect your bot to Discord first. Then its roles show up here.'" required />
    <PicksField v-model="onlyIn" label="Where?" :groups="channels" kind="channel" none="Everywhere" />
  </section>
</template>

<style scoped>
section {
  display: grid;
  gap: 22px;
}

section:not(:first-child) {
  padding-top: 24px;
  border-top: 2px solid var(--color-surface-hi);
}
</style>
