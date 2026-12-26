<script setup lang="ts">
import type { Limits } from '@evil-ui/design'
import { computed, useId } from 'vue'
import FieldFrame from '~/parts/FieldFrame.vue'

const props = defineProps<{ label: string; limits: Limits; from: string; to: string }>()
const value = defineModel<number>({ required: true })

const id = useId()
const share = computed(() => (value.value - props.limits.least) / (props.limits.most - props.limits.least))
const words = computed(() => `${Math.round(share.value * 100)} % from ${props.from} to ${props.to}`)
</script>

<template>
  <FieldFrame :label="label" :of="id">
    <input :id="id" v-model.number="value" type="range" :min="limits.least" :max="limits.most" :step="limits.step" :aria-valuetext="words" :style="{ '--share': `${share * 100}%` }">
    <p aria-hidden="true"><span>{{ from }}</span><span>{{ to }}</span></p>
  </FieldFrame>
</template>

<style scoped>
input {
  appearance: none;
  width: 100%;
  height: var(--tap);
  margin: 0;
  border-radius: var(--r-2);
  background: none;
  cursor: pointer;
}

input::-webkit-slider-runnable-track {
  height: 10px;
  border-radius: var(--r-pill);
  background: linear-gradient(to right, var(--color-accent-text) var(--share), var(--color-border-hi) var(--share));
}

input::-webkit-slider-thumb {
  appearance: none;
  width: 30px;
  height: 30px;
  margin-top: -10px;
  border: 5px solid var(--color-accent-text);
  border-radius: var(--r-pill);
  background: var(--color-surface);
}

input::-moz-range-track {
  height: 10px;
  border-radius: var(--r-pill);
  background: var(--color-border-hi);
}

input::-moz-range-progress {
  height: 10px;
  border-radius: var(--r-pill);
  background: var(--color-accent-text);
}

input::-moz-range-thumb {
  box-sizing: border-box;
  width: 30px;
  height: 30px;
  border: 5px solid var(--color-accent-text);
  border-radius: var(--r-pill);
  background: var(--color-surface);
}

p {
  display: flex;
  justify-content: space-between;
  margin-top: -8px;
  color: var(--color-text-dim);
  font-size: var(--font-size-sm);
}
</style>
