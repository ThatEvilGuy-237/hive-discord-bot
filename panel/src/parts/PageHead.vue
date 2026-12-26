<script setup lang="ts">
import IconMark from './IconMark.vue'

defineProps<{ title: string; line?: string; back?: { to: string; title: string } }>()
</script>

<template>
  <header class="head">
    <div>
      <RouterLink v-if="back" :to="back.to" class="back"><IconMark name="back" />{{ back.title }}</RouterLink>
      <h1>{{ title }}</h1>
      <p v-if="line">{{ line }}</p>
    </div>
    <div v-if="$slots.default" class="do"><slot /></div>
  </header>
</template>

<style scoped>
.head {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  justify-content: space-between;
  gap: 14px 24px;
}

p {
  margin-top: 6px;
  color: var(--color-text-dim);
  text-wrap: pretty;
}

.back {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  min-height: var(--tap);
  margin: -12px 0 2px -6px;
  padding-right: 12px;
  color: var(--color-text-dim);
  font-weight: 560;
  text-decoration: none;
}

.back:hover {
  color: var(--color-fg);
}

.do {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
}
</style>
