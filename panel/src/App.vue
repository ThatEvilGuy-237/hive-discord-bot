<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import AppShell from './shell/AppShell.vue'

const route = useRoute()
const isBare = computed(() => route.meta.isBare || route.matched.length === 0)
</script>

<template>
  <RouterView v-if="isBare" />
  <AppShell v-else>
    <RouterView />
  </AppShell>
</template>
