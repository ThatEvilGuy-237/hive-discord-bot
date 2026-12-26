<script setup lang="ts">
import { computed } from 'vue'
import PushButton from '~/parts/PushButton.vue'
import type { HomeView } from '~/shapes.ts'

const props = defineProps<{ home: HomeView }>()

const missing = computed(() => {
  const { discord, hive, channels } = props.home
  if (!hive.isOn && !hive.problem) return { title: 'Your bot has no Hive yet', words: 'Its agents live there. Give it a key, and you can try everything in the practice room.' }
  if (discord.status === 'off') return { title: 'Your bot is not on Discord yet', words: 'Give it the token of your bot. The practice room works already.' }
  if (discord.status === 'on' && discord.servers === 0) return { title: 'Your bot is on no server yet', words: 'Invite it to your server, then choose where it talks.' }
  return channels.length === 0 && discord.status === 'on' ? { title: 'Choose its first channel', words: 'Until then it is quiet everywhere.' } : null
})
</script>

<template>
  <section v-if="missing" class="next">
    <div>
      <h2>{{ missing.title }}</h2>
      <p>{{ missing.words }}</p>
    </div>
    <PushButton look="main" to="/setup">Go on</PushButton>
  </section>
</template>

<style scoped>
.next {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  justify-content: space-between;
  gap: 16px 28px;
  padding: 22px 24px;
  border-radius: var(--r-4);
  background: var(--color-accent-soft);
  box-shadow: inset 0 0 0 2px var(--color-accent-text);
}

p {
  max-width: 52ch;
  margin-top: 4px;
  color: var(--color-text-dim);
}
</style>
