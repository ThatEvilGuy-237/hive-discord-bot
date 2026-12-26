<script setup lang="ts">
import { MARK } from '~/look/mark.ts'

defineProps<{ size: number }>()
</script>

<template>
  <span :style="{ width: `${size}px`, height: `${size}px` }" aria-hidden="true" v-html="MARK" />
</template>

<style scoped>
span {
  display: block;
  flex: none;
}

span :deep(svg) {
  display: block;
  width: 100%;
  height: 100%;
}
</style>
