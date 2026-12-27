<script setup lang="ts">
import { useId } from 'vue'
import { FACES } from './ideas.ts'

const face = defineModel<string>({ required: true })
const name = useId()
</script>

<template>
  <fieldset>
    <legend>Its face</legend>
    <div>
      <label v-for="choice in FACES" :key="choice" :title="choice">
        <input v-model="face" type="radio" :name="name" :value="choice">
        <img :src="`/faces/${choice}.png`" :alt="choice" width="64" height="64">
      </label>
    </div>
  </fieldset>
</template>

<style scoped>
legend {
  margin-bottom: 9px;
  font-weight: 620;
}

div {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(64px, 1fr));
  gap: 10px;
}

label {
  position: relative;
  display: grid;
  border-radius: var(--r-face);
  cursor: pointer;
}

img {
  width: 100%;
  height: auto;
  border-radius: var(--r-face);
  opacity: 0.55;
  transition: opacity 140ms, scale 200ms var(--ease);
}

label:hover img {
  opacity: 0.85;
}

label:has(:checked) img {
  opacity: 1;
  scale: 1.04;
}

label:has(:checked) {
  box-shadow: 0 0 0 3px var(--color-surface), 0 0 0 6.5px var(--color-accent-text);
}

label:has(:focus-visible) {
  outline: 3px solid var(--color-accent-text);
  outline-offset: 8px;
}

input {
  position: absolute;
  opacity: 0;
}
</style>
