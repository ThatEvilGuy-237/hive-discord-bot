<script setup lang="ts">
import { computed, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { api } from '~/api.ts'
import FieldSheet from '~/fields/FieldSheet.vue'
import type { AvailableChoices, Command, Draft } from '~/shapes.ts'
import { bodyOf, ruleOf, typed } from './commands.ts'
import OptionList from './OptionList.vue'
import RuleForm from './RuleForm.vue'

const props = defineProps<{ command: Command; available: AvailableChoices }>()
const emit = defineEmits<{ close: []; changed: [] }>()

const rule = ref(ruleOf(props.command))
const isRuleChanged = computed(() => JSON.stringify(rule.value) !== JSON.stringify(ruleOf(props.command)))
const practice = computed(() => `/practice?write=${encodeURIComponent(typed(props.command))}`)
const save = computed(() => (props.command.isAlwaysThere ? undefined : (changes: Draft) => api.saveCommand(props.command.name, { ...bodyOf(props.command.isOn, rule.value), settings: changes })))
</script>

<template>
  <FieldSheet :title="`/${command.name}`" :about="command.about" :fields="command.settings" :available="available" :save="save" :is-more-changed="isRuleChanged" :try-at="practice" @close="emit('close')" @changed="emit('changed')">
    <OptionList v-if="command.options.length > 0" :command="command" />
    <p v-if="command.isAlwaysThere" class="note">This one is always there, for everybody. So people can see who listens to them, and can be forgotten. What it says stands under <RouterLink to="/settings">Settings</RouterLink>.</p>
    <template v-if="!command.isAlwaysThere" #more><RuleForm v-model="rule" :command="command" :available="available" /></template>
  </FieldSheet>
</template>

<style scoped>
.note {
  padding: 14px 18px;
  border-radius: var(--r-2);
  background: var(--color-surface-hi);
  color: var(--color-text-dim);
}
</style>
