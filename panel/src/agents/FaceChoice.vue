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
      <label v-for="one in FACES" :key="one" :title="one">
        <input v-model="face" type="radio" :name="name" :value="one">
        <img :src="`/faces/${one}.png`" :alt="one" width="64" height="64">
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
  border-radius: 38%;
  cursor: pointer;
}

img {
  width: 100%;
  height: auto;
  border-radius: 38%;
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
  box-shadow: 0 0 0 3px var(--card), 0 0 0 6.5px var(--honey);
}

label:has(:focus-visible) {
  outline: 3px solid var(--honey-hi);
  outline-offset: 8px;
}

input {
  position: absolute;
  opacity: 0;
}
</style>
