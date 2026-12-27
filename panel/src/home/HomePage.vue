<script setup lang="ts">
import { computed, ref } from 'vue'
import { useRoute } from 'vue-router'
import { api } from '~/api.ts'
import CardBox from '~/parts/CardBox.vue'
import EmptyNote from '~/parts/EmptyNote.vue'
import FaceDot from '~/parts/FaceDot.vue'
import IconMark from '~/parts/IconMark.vue'
import PushButton from '~/parts/PushButton.vue'
import StatePill from '~/parts/StatePill.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import { useWork } from '~/remote.ts'
import type { Channel, DiaryEntry } from '~/shapes.ts'
import { wayWords } from '~/words.ts'
import DiaryList from './DiaryList.vue'
import { useHome } from './home.ts'
import NextSteps from './NextSteps.vue'
import { discordState, hiveState } from './state.ts'

const { value: home, trouble, refresh } = useHome()
const { isBusy, run } = useWork()
const ready = useRoute().query.ready
const older = ref<DiaryEntry[]>([])
const isAtTheEnd = ref(false)

const discord = computed(() => home.value && discordState(home.value.discord))
const hive = computed(() => home.value && hiveState(home.value.hive))
const title = computed(() => {
  const { status, name } = home.value?.discord ?? {}
  if (!name) return 'Hello'
  return status === 'on' ? `${name} is on` : status === 'connecting' || status === 'away' ? `${name} is on its way` : `${name} is off`
})
const talking = computed(() => home.value?.channels.filter((channel) => channel.isOn) ?? [])
const entries = computed(() => {
  const fresh = home.value?.diary ?? []
  const last = fresh.at(-1)?.number ?? 0
  return [...fresh, ...older.value.filter((entry) => entry.number < last)]
})
const numbers = computed(() => {
  const today = home.value?.today
  return today && today.answered + today.joinedIn + today.wentWrong > 0
    ? [
        { number: today.answered, words: today.answered === 1 ? 'answer' : 'answers', isBad: false },
        { number: today.joinedIn, words: 'joined in', isBad: false },
        { number: today.wentWrong, words: 'went wrong', isBad: today.wentWrong > 0 },
      ]
    : []
})

const agentOf = (channel: Channel) => home.value?.agents.find((agent) => agent.name === channel.agent)

async function showMore() {
  const last = entries.value.at(-1)
  if (!last) return
  const more = await run(() => api.diary(last.number))
  if (!more) return
  older.value = [...older.value, ...more]
  isAtTheEnd.value = more.length === 0
}
</script>

<template>
  <div class="home">
    <header>
      <div class="top">
        <h1>{{ title }}</h1>
        <RouterLink to="/settings" class="gear"><IconMark name="settings" /><span class="only-heard">Settings</span></RouterLink>
      </div>
      <p v-if="discord && hive" class="states">
        <StatePill :state="discord.state">{{ discord.words }}</StatePill>
        <StatePill :state="hive.state">{{ hive.words }}</StatePill>
      </p>
    </header>

    <TroubleNote v-if="trouble" :words="trouble"><PushButton icon="again" @click="refresh">Try again</PushButton></TroubleNote>
    <template v-if="home">
      <TroubleNote v-if="home.discord.problem" :words="home.discord.problem">
        <PushButton v-if="home.discord.settingsLink" :href="home.discord.settingsLink" icon="open">Open its page</PushButton>
        <PushButton to="/settings">Settings</PushButton>
      </TroubleNote>
      <TroubleNote v-if="home.hive.problem" :words="home.hive.problem"><PushButton to="/settings">Settings</PushButton></TroubleNote>
      <NextSteps :home="home" />
      <p v-if="ready" class="ready" role="status"><strong>All set.</strong> Go to #{{ ready }} on Discord and write <b>@{{ home.discord.name }} hello</b>.</p>

      <section v-if="numbers.length > 0">
        <h2 class="when">The last 24 hours</h2>
        <ul class="numbers">
          <li v-for="count in numbers" :key="count.words" :class="{ bad: count.isBad }"><strong>{{ count.number }}</strong> {{ count.words }}</li>
        </ul>
      </section>

      <div class="columns">
        <CardBox v-if="talking.length > 0" class="aside" title="Where it talks">
          <template #aside><RouterLink to="/channels" class="all">All channels</RouterLink></template>
          <ul class="places">
            <li v-for="channel in talking" :key="channel.id">
              <RouterLink :to="{ path: '/channels', query: { open: channel.id } }">
                <FaceDot :name="channel.agent" :title="agentOf(channel)?.displayName" :picture="agentOf(channel)?.picture" />
                <span class="place">
                  <strong>{{ channel.isPrivate ? channel.name : `#${channel.name}` }}</strong>
                  <span>{{ agentOf(channel)?.displayName ?? channel.agent }}</span>
                  <span class="way">{{ channel.isPrivate ? 'Answers everything' : wayWords(channel.way) }}</span>
                </span>
              </RouterLink>
            </li>
          </ul>
        </CardBox>

        <CardBox v-if="entries.length > 0" title="What happened">
          <DiaryList :entries="entries" />
          <PushButton v-if="entries.length >= 12 && !isAtTheEnd" class="more" :busy="isBusy" @click="showMore">Show more</PushButton>
        </CardBox>
        <EmptyNote v-else title="Nothing happened yet" words="What your agents say on Discord and in the practice room shows up here.">
          <PushButton v-if="home.hive.isOn" to="/practice" icon="bubble">To the practice room</PushButton>
        </EmptyNote>
      </div>
    </template>
  </div>
</template>

<style scoped>
.home {
  display: grid;
  gap: 22px;
}

.top {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
}

.gear {
  display: none;
}

@media (max-width: 899px) {
  .gear {
    display: grid;
    flex: none;
    place-items: center;
    width: var(--tap);
    height: var(--tap);
    margin-block: -6px;
    border-radius: var(--r-pill);
    background: var(--color-surface);
    color: var(--color-text-dim);
  }
}

.states {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  margin-top: 14px;
}

.ready {
  padding: 18px 22px;
  border-radius: var(--r-4);
  background: var(--soft-ok);
  box-shadow: inset 0 0 0 2px var(--color-ok);
}

.ready b {
  padding: 2px 9px;
  border-radius: var(--r-1);
  background: var(--color-surface-hi);
  font-weight: 600;
}

.when {
  margin-bottom: 6px;
  color: var(--color-muted);
  font-size: var(--font-size-sm);
  font-weight: 500;
}

.numbers {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, max-content));
  gap: 0 clamp(26px, 8vw, 64px);
  color: var(--color-text-dim);
}

.numbers strong {
  display: block;
  color: var(--color-fg);
  font-size: 2.6rem;
  font-weight: 720;
  font-variant-numeric: tabular-nums;
  letter-spacing: -0.03em;
  line-height: 1.1;
}

.numbers .bad,
.bad strong {
  color: var(--color-danger);
}

.columns {
  display: grid;
  gap: 16px;
}

@media (min-width: 1180px) {
  .columns:has(.aside) {
    grid-template-columns: minmax(0, 1fr) 330px;
    align-items: start;
  }

  .aside {
    order: 1;
  }
}

.all {
  display: inline-flex;
  align-items: center;
  min-height: var(--tap);
  margin-block: -12px;
  color: var(--color-text-dim);
  font-size: var(--font-size-sm);
  text-underline-offset: 3px;
}

.places {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(min(100%, 260px), 1fr));
  gap: 10px;
}

.places a {
  display: flex;
  gap: 14px;
  align-items: center;
  height: 100%;
  padding: 14px 16px;
  border-radius: var(--r-3);
  background: var(--color-surface-hi);
  text-decoration: none;
  transition: background-color 140ms;
}

.places a:hover {
  background: var(--color-border);
}

.place {
  display: grid;
  min-width: 0;
}

.place > * {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.place strong {
  font-weight: 680;
}

.place span {
  color: var(--color-text-dim);
  font-size: var(--font-size-sm);
}

.place .way {
  color: var(--color-muted);
  line-height: 1.35;
  white-space: normal;
}

.more {
  justify-self: start;
}
</style>
