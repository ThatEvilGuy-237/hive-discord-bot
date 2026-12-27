<script setup lang="ts">
import { computed, type Component } from 'vue'
import type { ChoiceGroup } from '~/parts/picks.ts'
import RadioList from '~/parts/RadioList.vue'
import SelectField from '~/parts/SelectField.vue'
import SwitchRow from '~/parts/SwitchRow.vue'
import type { AvailableChoices, Field, FieldKind, FieldValue } from '~/shapes.ts'
import { backWords, isPickKind, picksOf, plainOf } from './fields.ts'
import LinesField from './LinesField.vue'
import NumberField from './NumberField.vue'
import PicksField from './PicksField.vue'
import SecretField from './SecretField.vue'
import TimeField from './TimeField.vue'
import WordsField from './WordsField.vue'

const MOST_RADIOS = 5
const WRITTEN: Partial<Record<FieldKind, Component>> = { 'whole-number': NumberField, number: NumberField, time: TimeField, list: LinesField, text: WordsField, secret: SecretField }

const props = defineProps<{ field: Field; available: AvailableChoices }>()
const value = defineModel<FieldValue>({ required: true, type: null })

const flag = computed({ get: () => value.value === true, set: (now) => (value.value = now) })
const many = computed({ get: () => (Array.isArray(value.value) ? value.value : []), set: (now) => (value.value = now) })
const one = computed({ get: () => (typeof value.value === 'string' ? value.value : ''), set: (now) => (value.value = now || null) })

const isChoice = computed(() => props.field.kind === 'choice')
const groups = computed<ChoiceGroup[]>(() => {
  const { kind, choices, value: saved } = props.field
  if (isChoice.value) return [{ title: '', choices: choices.map((choice) => ({ id: choice.value, label: choice.title })) }]
  return isPickKind(kind) ? picksOf(kind, saved, props.available) : []
})
const back = computed(() => backWords(props.field, value.value))
</script>

<template>
  <component :is="WRITTEN[field.kind]" v-if="WRITTEN[field.kind]" v-model="value" :field="field">
    <template #aside><button v-if="back" type="button" @click="value = plainOf(field.usual)">{{ back }}</button></template>
  </component>
  <SwitchRow v-else-if="field.kind === 'switch'" v-model="flag" :title="field.title" :about="field.hint" />
  <RadioList v-else-if="isChoice && !field.mayBeEmpty && field.choices.length <= MOST_RADIOS" v-model="one" :label="field.title" :hint="field.hint" :choices="field.choices" />
  <PicksField v-else-if="field.isMany && isPickKind(field.kind)" v-model="many" :label="field.title" :hint="field.hint" :groups="groups" :kind="field.kind" />
  <SelectField v-else v-model="one" :label="field.title" :hint="field.hint" :groups="groups" :empty="field.mayBeEmpty ? (isChoice ? 'Nothing' : `No ${field.kind}`) : undefined" />
</template>

<style scoped>
button {
  justify-self: start;
  min-height: 32px;
  margin-block: -4px;
  padding: 0;
  border: 0;
  background: none;
  color: var(--color-text-dim);
  font-size: var(--font-size-sm);
  text-decoration: underline;
  text-underline-offset: 3px;
}

button:hover {
  color: var(--color-fg);
}
</style>
