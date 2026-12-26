<script setup lang="ts">
import type { ChoiceGroup } from './picks.ts'

defineProps<{ groups: ChoiceGroup[] }>()
</script>

<template>
  <template v-for="group in groups" :key="group.title">
    <optgroup v-if="group.title" :label="group.title">
      <option v-for="choice in group.choices" :key="choice.id" :value="choice.id" :disabled="choice.isBlocked">{{ choice.label }}</option>
    </optgroup>
    <template v-else>
      <option v-for="choice in group.choices" :key="choice.id" :value="choice.id" :disabled="choice.isBlocked">{{ choice.label }}</option>
    </template>
  </template>
</template>
