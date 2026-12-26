<script setup lang="ts">
import IconMark from './IconMark.vue'
import type { IconName } from './icons.ts'

defineProps<{ name: IconName }>()
</script>

<template>
  <span class="tile"><IconMark :name="name" /></span>
</template>

<style scoped>
.tile {
  display: grid;
  place-items: center;
  width: 50px;
  height: 50px;
  border-radius: 34%;
  background: var(--raised);
  color: var(--honey);
}
</style>
