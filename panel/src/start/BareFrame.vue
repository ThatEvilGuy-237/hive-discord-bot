<script setup lang="ts">
import BotMark from '~/parts/BotMark.vue'

defineProps<{ title: string; line?: string; steps?: number; step?: number }>()
</script>

<template>
  <main class="bare">
    <div class="sheet">
      <BotMark :size="64" />
      <div v-if="steps && step" class="steps" role="img" :aria-label="`Step ${step} of ${steps}`">
        <i v-for="number in steps" :key="number" :class="{ done: number < step, now: number === step }" />
      </div>
      <header>
        <h1>{{ title }}</h1>
        <p v-if="line">{{ line }}</p>
      </header>
      <slot />
    </div>
  </main>
</template>

<style scoped>
.bare {
  display: grid;
  align-items: start;
  justify-items: center;
  min-height: 100dvh;
  padding: clamp(20px, 7vh, 84px) 18px calc(40px + env(safe-area-inset-bottom));
}

.sheet {
  display: grid;
  gap: 24px;
  width: 100%;
  max-width: 540px;
}

.steps {
  display: grid;
  grid-auto-columns: 1fr;
  grid-auto-flow: column;
  gap: 7px;
}

.steps i {
  height: 9px;
  border-radius: var(--r-pill);
  background: var(--color-surface-hi);
}

.steps .done {
  background: var(--color-ok);
}

.steps .now {
  background: var(--color-accent-text);
}

header p {
  margin-top: 8px;
  color: var(--color-text-dim);
  text-wrap: pretty;
}
</style>
