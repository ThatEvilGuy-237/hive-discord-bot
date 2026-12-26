<script setup lang="ts">
import { computed } from 'vue'
import { colourOf, initialOf } from '~/words.ts'

const props = defineProps<{ name: string; title?: string; picture?: string; size?: number }>()

const address = computed(() => (props.picture ? `/api/agents/${encodeURIComponent(props.name)}/picture?${encodeURIComponent(props.picture)}` : null))
</script>

<template>
  <span class="face" :style="{ '--size': `${size ?? 44}px`, '--colour': colourOf(name) }" aria-hidden="true">
    <img v-if="address" :src="address" alt="">
    <template v-else>{{ initialOf(title ?? name) }}</template>
  </span>
</template>

<style scoped>
.face {
  display: grid;
  flex: none;
  place-items: center;
  width: var(--size);
  height: var(--size);
  overflow: hidden;
  border-radius: var(--r-face);
  background: var(--colour);
  color: var(--on-face);
  font-size: calc(var(--size) * 0.46);
  font-weight: 750;
  line-height: 1;
}

img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}
</style>
