<script setup lang="ts">
import { computed, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { api } from '~/api.ts'
import EmptyNote from '~/parts/EmptyNote.vue'
import PageHead from '~/parts/PageHead.vue'
import PushButton from '~/parts/PushButton.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import { useRemote } from '~/remote.ts'
import type { Agent } from '~/shapes.ts'
import AgentCard from './AgentCard.vue'
import NewAgentSheet from './NewAgentSheet.vue'

const route = useRoute()
const router = useRouter()
const { value: view, trouble, refresh } = useRemote('agents', api.agents)
const isMaking = ref(route.query.make !== undefined)
const made = ref<Agent | null>(null)

const hasHive = computed(() => Boolean(view.value?.hiveHost))
const inOrder = computed(() => [...(view.value?.agents ?? [])].sort((agent, other) => Number(other.channels.length > 0) - Number(agent.channels.length > 0) || agent.displayName.localeCompare(other.displayName)))

function close() {
  isMaking.value = false
  if (route.query.make !== undefined) void router.replace('/agents')
}

async function welcome(agent: Agent) {
  made.value = agent
  await refresh()
}
</script>

<template>
  <div class="page">
    <PageHead title="Agents" line="They live in the Hive. Here they get a place on Discord.">
      <PushButton v-if="hasHive && inOrder.length > 0" look="main" icon="plus" @click="isMaking = true">Make an agent</PushButton>
    </PageHead>
    <TroubleNote v-if="trouble" :words="trouble" />

    <template v-if="view">
      <section v-if="made" class="made" role="status">
        <p><strong>{{ made.displayName }} is there.</strong> Talk to it first, or give it a channel.</p>
        <PushButton look="main" icon="bubble" :to="`/practice?agent=${made.name}`">Try it</PushButton>
        <PushButton :to="`/channels?add=${made.name}`" icon="plus">Give it a channel</PushButton>
      </section>
      <EmptyNote v-if="!hasHive" title="Your bot has no Hive yet" words="The agents live in the Hive. Give your bot a key for it, and they show up here.">
        <PushButton look="main" to="/setup">Go on</PushButton>
      </EmptyNote>
      <EmptyNote v-else-if="inOrder.length === 0" title="No agent yet" words="A name and a task are enough to make one.">
        <PushButton look="main" icon="plus" @click="isMaking = true">Make an agent</PushButton>
      </EmptyNote>
      <ul v-else>
        <AgentCard v-for="agent in inOrder" :key="agent.name" :agent="agent" @changed="refresh" />
      </ul>
      <p v-if="inOrder.length > 0" class="more">What your own code lets them do stands under <RouterLink to="/commands">Commands</RouterLink>.</p>
    </template>
    <NewAgentSheet v-if="isMaking" @close="close" @made="welcome" />
  </div>
</template>

<style scoped>
.page {
  display: grid;
  gap: 24px;
}

ul {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(min(100%, 340px), 1fr));
  gap: 14px;
}

.more {
  color: var(--color-text-dim);
}

.made {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 10px;
  padding: 16px 16px 16px 22px;
  border-radius: var(--r-4);
  background: var(--soft-ok);
  box-shadow: inset 0 0 0 2px var(--color-ok);
}

.made p {
  flex: 1;
  min-width: min(100%, 18rem);
}
</style>
