<script setup lang="ts">
defineProps<{ title: string; line?: string; steps?: number; step?: number }>()
</script>

<template>
  <main class="bare">
    <div class="sheet">
      <img src="/icons/icon.svg" alt="" width="64" height="64">
      <div v-if="steps && step" class="steps" role="img" :aria-label="`Step ${step} of ${steps}`">
        <i v-for="one in steps" :key="one" :class="{ done: one < step, now: one === step }" />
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
  border-radius: 5px;
  background: var(--raised);
}

.steps .done {
  background: var(--mint);
}

.steps .now {
  background: var(--honey);
}

header p {
  margin-top: 8px;
  color: var(--text-2);
  text-wrap: pretty;
}
</style>
