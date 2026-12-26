<script setup lang="ts">
defineProps<{ title: string; line?: string }>()
</script>

<template>
  <header class="head">
    <div>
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
  color: var(--text-2);
  text-wrap: pretty;
}

.do {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
}
</style>
