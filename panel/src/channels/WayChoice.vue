<script setup lang="ts">
import { useId } from 'vue'
import WayPicture from '~/parts/WayPicture.vue'
import type { SpeakWay } from '~/shapes.ts'
import { WAYS } from '~/words.ts'

const way = defineModel<SpeakWay>({ required: true })
const name = useId()
</script>

<template>
  <fieldset>
    <legend>When does it speak?</legend>
    <label v-for="choice in WAYS" :key="choice.value">
      <input v-model="way" type="radio" :name="name" :value="choice.value">
      <WayPicture :way="choice.value" />
      <span>
        <strong>{{ choice.title }}</strong>
        <span class="about">{{ choice.about }}</span>
      </span>
    </label>
  </fieldset>
</template>

<style scoped>
fieldset {
  display: grid;
  gap: 10px;
}

legend {
  margin-bottom: 10px;
  font-weight: 620;
}

label {
  position: relative;
  display: flex;
  align-items: center;
  gap: 18px;
  padding: 16px 18px;
  border-radius: var(--r-3);
  background: var(--color-surface-hi);
  cursor: pointer;
  transition: background-color 140ms, box-shadow 140ms;
}

label:hover {
  background: var(--color-border);
}

label:has(:checked) {
  background: var(--color-accent-soft);
  box-shadow: inset 0 0 0 2.5px var(--color-accent-text);
}

label:has(:focus-visible) {
  outline: 3px solid var(--color-accent-text);
  outline-offset: 3px;
}

input {
  position: absolute;
  opacity: 0;
}

strong {
  display: block;
  font-weight: 650;
}

.about {
  display: block;
  color: var(--color-text-dim);
  font-size: var(--font-size-sm);
}

@media (max-width: 480px) {
  label {
    gap: 14px;
    padding: 14px;
  }

  label :deep(svg) {
    width: 72px;
    height: 45px;
  }
}
</style>
