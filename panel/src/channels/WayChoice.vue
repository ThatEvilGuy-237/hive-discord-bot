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
    <label v-for="one in WAYS" :key="one.value">
      <input v-model="way" type="radio" :name="name" :value="one.value">
      <WayPicture :way="one.value" />
      <span>
        <strong>{{ one.title }}</strong>
        <span class="about">{{ one.about }}</span>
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
  border-radius: 18px;
  background: var(--raised);
  cursor: pointer;
  transition: background-color 140ms, box-shadow 140ms;
}

label:hover {
  background: var(--line);
}

label:has(:checked) {
  background: var(--soft-honey);
  box-shadow: inset 0 0 0 2.5px var(--honey);
}

label:has(:focus-visible) {
  outline: 3px solid var(--honey-hi);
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
  color: var(--text-2);
  font-size: var(--small);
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
