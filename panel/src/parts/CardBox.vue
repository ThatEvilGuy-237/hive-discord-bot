<script setup lang="ts">
defineProps<{ title?: string }>()
</script>

<template>
  <section class="card">
    <header v-if="title">
      <h2>{{ title }}</h2>
      <slot name="aside" />
    </header>
    <slot />
  </section>
</template>

<style scoped>
.card {
  display: grid;
  gap: 18px;
  min-width: 0;
  padding: 22px 24px 24px;
  border-radius: var(--r-4);
  background: var(--color-surface);
}

header {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  justify-content: space-between;
  gap: 8px 16px;
}

@media (max-width: 599px) {
  .card {
    padding: 18px 18px 20px;
  }
}
</style>
