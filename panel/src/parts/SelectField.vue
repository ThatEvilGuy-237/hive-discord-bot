<script setup lang="ts">
import { useId } from 'vue'
import ChoiceOptions from './ChoiceOptions.vue'
import FieldFrame from './FieldFrame.vue'
import PickBox from './PickBox.vue'
import type { ChoiceGroup } from './picks.ts'

defineProps<{ label: string; groups: ChoiceGroup[]; hint?: string; empty?: string; required?: boolean }>()
const chosen = defineModel<string>({ required: true })
const id = useId()
</script>

<template>
  <FieldFrame :label="label" :of="id" :hint="hint">
    <PickBox>
      <select :id="id" v-model="chosen" class="box" :required="required" :aria-describedby="hint ? `${id}-hint` : undefined">
        <option v-if="empty" value="" :disabled="required">{{ empty }}</option>
        <ChoiceOptions :groups="groups" />
      </select>
    </PickBox>
  </FieldFrame>
</template>
