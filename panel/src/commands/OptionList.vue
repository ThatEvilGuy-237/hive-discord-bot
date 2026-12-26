<script setup lang="ts">
import type { Command } from '~/shapes.ts'
import { optionLine } from './commands.ts'

defineProps<{ command: Command }>()
</script>

<template>
  <section>
    <h2>What people fill in</h2>
    <p class="typed" aria-hidden="true"><b>/{{ command.name }}</b> <i v-for="option in command.options" :key="option.name">{{ option.name }}</i></p>
    <dl>
      <div v-for="option in command.options" :key="option.name">
        <dt>{{ option.name }}</dt>
        <dd><p v-if="option.about !== option.name">{{ option.about }}</p><p class="kind">{{ optionLine(option) }}</p></dd>
      </div>
    </dl>
  </section>
</template>

<style scoped>
section {
  display: grid;
  gap: 12px;
}

h2 {
  font-size: 1rem;
  font-weight: 620;
}

.typed {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 8px;
  padding: 12px 16px;
  border-radius: var(--round);
  background: var(--field);
}

.typed b {
  font-weight: 640;
}

.typed i {
  padding: 3px 11px;
  border-radius: 9px;
  background: var(--raised);
  color: var(--text-2);
  font-size: var(--small);
  font-style: normal;
}

dl {
  display: grid;
  grid-template-columns: fit-content(40%) minmax(0, 1fr);
  gap: 12px 18px;
  font-size: var(--small);
}

dl div {
  display: contents;
}

dt {
  overflow-wrap: anywhere;
  font-weight: 620;
}

dd {
  color: var(--text-2);
}

.kind {
  color: var(--text-3);
}
</style>
