<script setup lang="ts">
import { DESIGNS, designFrom, isSameDesign, tokensOf, type Design } from '@evil-ui/design'
import { useId } from 'vue'
import DesignScene from './DesignScene.vue'

const design = defineModel<Design>({ required: true })
const name = useId()
const isChosen = (choice: Design) => isSameDesign(designFrom(choice), design.value)
</script>

<template>
  <fieldset>
    <legend>Ready designs</legend>
    <div class="all">
      <label v-for="choice in DESIGNS" :key="choice.name" :style="tokensOf(choice)">
        <input type="radio" :name="name" :checked="isChosen(choice)" @change="design = designFrom(choice)">
        <DesignScene :design="choice" />
        <span class="title">{{ choice.title }}</span>
      </label>
    </div>
  </fieldset>
</template>

<style scoped>
legend {
  margin-bottom: 12px;
  color: var(--color-text-dim);
  font-size: 1.2rem;
  font-weight: 650;
}

.all {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(max(150px, 17.5%), 1fr));
  gap: 14px;
}

label {
  position: relative;
  display: grid;
  overflow: hidden;
  border-radius: var(--r-4);
  background: var(--color-surface-hi);
  color: var(--color-fg);
  cursor: pointer;
  transition: translate 180ms var(--ease);
}

label:hover {
  translate: 0 -2px;
}

label:has(:checked)::after {
  content: "";
  position: absolute;
  inset: 0;
  border: 4px solid var(--color-accent-text);
  border-radius: inherit;
  pointer-events: none;
}

label:has(:focus-visible) {
  outline: 3px solid var(--color-accent-text);
  outline-offset: 3px;
}

input {
  position: absolute;
  opacity: 0;
}

.title {
  padding: 11px 14px 13px;
  font-family: var(--font-family);
  font-weight: 640;
  line-height: 1.2;
}
</style>
