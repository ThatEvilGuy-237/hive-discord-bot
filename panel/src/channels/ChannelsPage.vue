<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { api } from '~/api.ts'
import EmptyNote from '~/parts/EmptyNote.vue'
import PageHead from '~/parts/PageHead.vue'
import PushButton from '~/parts/PushButton.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import { useRemote, useWork } from '~/remote.ts'
import type { Channel } from '~/shapes.ts'
import { PRIVATE } from './channel-draft.ts'
import ChannelRow from './ChannelRow.vue'
import ChannelSheet from './ChannelSheet.vue'

const route = useRoute()
const router = useRouter()
const { value: view, trouble, refresh } = useRemote('channels', api.channels, 'home')
const { trouble: turning, run } = useWork()
const openId = ref<string | null>(null)
const isAdding = ref(false)

const serverOf = (channel: Channel) => channel.serverName ?? 'Elsewhere'
const places = computed(() => view.value?.channels.filter((channel) => !channel.isPrivate) ?? [])
const servers = computed(() => [...new Set(places.value.map(serverOf))].map((name) => ({ name, channels: places.value.filter((channel) => serverOf(channel) === name) })))
const alone = computed(() => view.value?.channels.find((channel) => channel.isPrivate))
const chosen = computed(() => view.value?.channels.find((channel) => channel.id === openId.value) ?? null)
const isOnAServer = computed(() => (view.value?.servers.length ?? 0) > 0)

const agentOf = (channel: Channel) => view.value?.agents.find((agent) => agent.name === channel.agent)
const isWithoutAgent = (channel: Channel) => (view.value?.agents.length ?? 0) > 0 && !agentOf(channel)

async function turn(channel: Channel, isOn: boolean) {
  await run(() => api.saveChannel(channel.id, { agent: channel.agent, way: channel.way, listensAlong: channel.listensAlong, isOn }))
  await refresh()
}

const wanted = computed(() => (typeof route.query.add === 'string' ? route.query.add : undefined))

function close() {
  openId.value = null
  isAdding.value = false
  if (route.fullPath !== '/channels') void router.replace('/channels')
}

watch(
  [view, () => route.query.open, wanted],
  ([known, place, agent]) => {
    if (!known) return
    if (typeof place === 'string') openId.value = place
    else if (agent && isOnAServer.value) isAdding.value = true
  },
  { immediate: true },
)
</script>

<template>
  <div class="page">
    <PageHead title="Channels" line="Where your agents talk, and when.">
      <PushButton v-if="isOnAServer && places.length > 0" look="main" icon="plus" @click="isAdding = true">Add a channel</PushButton>
    </PageHead>
    <TroubleNote v-if="trouble ?? turning" :words="(trouble ?? turning)!" />

    <template v-if="view">
      <EmptyNote v-if="!isOnAServer && places.length === 0" title="Your bot is on no server yet" words="Connect it to Discord and invite it. Until then you can try everything in the practice room.">
        <PushButton look="main" to="/setup">Go on</PushButton>
        <PushButton to="/practice" icon="bubble">Practice room</PushButton>
      </EmptyNote>
      <EmptyNote v-else-if="places.length === 0" title="Choose its first channel" words="Until then it is quiet everywhere.">
        <PushButton look="main" icon="plus" @click="isAdding = true">Add a channel</PushButton>
      </EmptyNote>

      <section v-for="server in servers" :key="server.name">
        <h2>{{ server.name }}</h2>
        <ul>
          <ChannelRow v-for="channel in server.channels" :key="channel.id" :channel="channel" :agent="agentOf(channel)" :is-without-agent="isWithoutAgent(channel)" @open="openId = channel.id" @turn="(isOn) => turn(channel, isOn)" />
        </ul>
      </section>

      <section v-if="isOnAServer || alone">
        <h2>Alone with somebody</h2>
        <ul v-if="alone">
          <ChannelRow :channel="alone" :agent="agentOf(alone)" :is-without-agent="isWithoutAgent(alone)" @open="openId = PRIVATE" @turn="(isOn) => turn(alone!, isOn)" />
        </ul>
        <div v-else class="closed">
          <p>Private messages to your bot stay without an answer.</p>
          <PushButton @click="openId = PRIVATE">Answer them too</PushButton>
        </div>
      </section>
      <ChannelSheet v-if="isAdding || openId === PRIVATE || chosen" :key="openId ?? 'new'" :id="openId ?? undefined" :view="view" :channel="chosen" :wanted="wanted" @close="close" @changed="refresh" />
    </template>
  </div>
</template>

<style scoped>
.page {
  display: grid;
  gap: 26px;
}

h2 {
  margin-bottom: 12px;
  color: var(--color-text-dim);
}

ul {
  display: grid;
  gap: 10px;
}

.closed {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  justify-content: space-between;
  gap: 12px 20px;
  padding: 16px 18px;
  border: 2px dashed var(--color-border);
  border-radius: var(--r-3);
  color: var(--color-text-dim);
}
</style>
