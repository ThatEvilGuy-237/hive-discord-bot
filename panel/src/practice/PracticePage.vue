<script setup lang="ts">
import { computed, nextTick, ref, useTemplateRef, watch } from 'vue'
import { useRoute } from 'vue-router'
import { api } from '~/api.ts'
import EmptyNote from '~/parts/EmptyNote.vue'
import PageHead from '~/parts/PageHead.vue'
import PickBox from '~/parts/PickBox.vue'
import PushButton from '~/parts/PushButton.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import WayPicture from '~/parts/WayPicture.vue'
import { useRemote, useWork } from '~/remote.ts'
import type { PracticeView, SpeakWay } from '~/shapes.ts'
import { WAYS } from '~/words.ts'
import PracticeBubble from './PracticeBubble.vue'
import PracticeComposer from './PracticeComposer.vue'

const route = useRoute()
const { value: room, trouble, refresh } = useRemote('practice', api.practice, 'practice')
const { value: view } = useRemote('agents', api.agents)
const { isBusy, trouble: refused, run } = useWork()
const end = useTemplateRef('end')
const speaker = ref('')
const start = typeof route.query.write === 'string' ? route.query.write : undefined

const usable = computed(() => view.value?.agents.filter((known) => !known.problem) ?? [])
const agent = computed(() => view.value?.agents.find((known) => known.name === room.value?.agent))
const hint = computed(() => {
  if (room.value?.way === 'something-to-add') return 'Let two of them talk to each other. After a pause of four seconds it thinks about joining in. On Discord that takes twenty.'
  return room.value?.way === 'always' ? 'It answers everything you write here.' : 'Talk to it, or let the others talk to each other first. Your own commands work too, like /roll.'
})

const show = (fresh?: PracticeView) => {
  if (fresh) room.value = fresh
}
const begin = async (name: string, way: SpeakWay) => show(await run(() => api.beginPractice(name, way)))
const startOver = async () => show(await run(api.startOver))

async function say(person: string, text: string, isForTheAgent: boolean) {
  speaker.value = person
  show(await run(() => api.say(person, text, isForTheAgent)))
}

async function answer(question: string, isYes: boolean, words?: string) {
  show(await run(() => api.answer(question, speaker.value || (room.value?.people[0] ?? ''), isYes, words)))
  await refresh()
}

watch([usable, room], ([agents, now]) => {
  if (!now || agents.length === 0 || isBusy.value || refused.value) return
  const wanted = agents.find((known) => known.name === route.query.agent)?.name
  if (!now.agent || (wanted && wanted !== now.agent && !speaker.value)) void begin(wanted ?? agents[0]!.name, now.way)
})

watch(
  () => [room.value?.lines.length, room.value?.isTyping],
  () => void nextTick(() => end.value?.scrollIntoView({ block: 'end', behavior: 'smooth' })),
)
</script>

<template>
  <div class="page">
    <PageHead title="Practice room" line="A pretend channel with three people. The agent and its answers are real.">
      <PushButton v-if="room && room.lines.length > 0" icon="again" :busy="isBusy" @click="startOver">Start over</PushButton>
    </PageHead>
    <TroubleNote v-if="trouble ?? refused" :words="(trouble ?? refused)!" />

    <EmptyNote v-if="view && usable.length === 0" title="Nobody to practice with yet" :words="view.hiveHost ? 'Make an agent first.' : 'Give your bot a key for your Hive first.'">
      <PushButton v-if="view.hiveHost" look="main" icon="plus" to="/agents?make=1">Make an agent</PushButton>
      <PushButton v-else look="main" to="/setup">Go on</PushButton>
    </EmptyNote>

    <template v-else-if="room?.agent && view">
      <div class="choices">
        <label>
          <span>Agent</span>
          <PickBox>
            <select :value="room.agent" @change="(event) => begin((event.target as HTMLSelectElement).value, room!.way)">
              <option v-for="choice in usable" :key="choice.name" :value="choice.name">{{ choice.displayName }}</option>
            </select>
          </PickBox>
        </label>
        <label>
          <span>Speaks</span>
          <PickBox>
            <select :value="room.way" @change="(event) => begin(room!.agent!, (event.target as HTMLSelectElement).value as SpeakWay)">
              <option v-for="way in WAYS" :key="way.value" :value="way.value">{{ way.short }}</option>
            </select>
          </PickBox>
        </label>
      </div>

      <div v-if="room.lines.length === 0" class="hint">
        <WayPicture :way="room.way" />
        <p>{{ hint }}</p>
      </div>
      <ol aria-live="polite">
        <PracticeBubble v-for="line in room.lines" :key="line.number" :line="line" :agent="agent" @answer="(isYes, words) => answer(line.question!.id, isYes, words)" />
        <li v-if="room.isTyping" class="typing"><span class="only-heard">{{ agent?.displayName }} is writing</span><i /><i /><i /></li>
      </ol>
      <div ref="end" class="end" />
      <PracticeComposer class="composer" :people="room.people" :agent="agent?.displayName ?? room.agent" :way="room.way" :busy="isBusy" :start="start" @say="say" />
    </template>
  </div>
</template>

<style scoped>
.page {
  display: flex;
  flex-direction: column;
  gap: 20px;
  min-height: calc(100dvh - 94px);
}

.choices {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
}

.choices label {
  display: grid;
  flex: 1 1 200px;
  gap: 5px;
  max-width: 340px;
  color: var(--color-text-dim);
  font-size: var(--font-size-sm);
}

select {
  width: 100%;
  min-height: var(--tap);
  padding-left: 16px;
  border: 0;
  border-radius: var(--r-2);
  background: var(--color-surface);
  color: var(--color-fg);
  font-size: var(--font-size-base);
  font-weight: 600;
}

.hint {
  display: grid;
  gap: 22px;
  justify-items: center;
  max-width: 46ch;
  margin: auto;
  color: var(--color-text-dim);
  text-align: center;
  text-wrap: pretty;
}

.hint svg {
  width: 176px;
  height: 110px;
}

ol {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.typing {
  display: flex;
  align-self: flex-end;
  gap: 6px;
  padding: 16px 20px;
  border-radius: var(--r-3) var(--r-3) var(--r-tail);
  background: var(--color-accent);
}

.typing i {
  width: 8px;
  height: 8px;
  border-radius: 50%;
  background: var(--color-on-accent);
  animation: hop 1s infinite;
}

.typing i:nth-of-type(2) {
  animation-delay: 140ms;
}

.typing i:nth-of-type(3) {
  animation-delay: 280ms;
}

.end {
  scroll-margin-bottom: 220px;
}

.composer {
  position: sticky;
  bottom: 16px;
  margin-top: auto;
}

@media (max-width: 899px) {
  .page {
    gap: 16px;
    min-height: calc(100dvh - 130px);
  }

  .choices {
    flex-wrap: nowrap;
  }

  .choices label {
    flex: 1 1 0;
    min-width: 0;
  }

  .composer {
    bottom: calc(76px + env(safe-area-inset-bottom));
    margin-inline: -6px;
  }

  .end {
    scroll-margin-bottom: 280px;
  }
}

@keyframes hop {
  0%,
  60%,
  100% {
    translate: 0;
  }

  30% {
    translate: 0 -6px;
  }
}
</style>
