<script setup lang="ts">
import { computed } from 'vue'
import FaceDot from '~/parts/FaceDot.vue'
import WayPicture from '~/parts/WayPicture.vue'
import type { Agent, Channel } from '~/shapes.ts'
import { wayWords } from '~/words.ts'

const props = defineProps<{ channel: Channel; agent?: Agent; isWithoutAgent: boolean }>()
const emit = defineEmits<{ open: []; turn: [isOn: boolean] }>()

const name = computed(() => (props.channel.isPrivate ? props.channel.name : `#${props.channel.name}`))
const problem = computed(() => {
  if (props.channel.isGone) return 'Your bot may not write here any more'
  return props.isWithoutAgent ? 'This agent is gone from the Hive' : null
})
const way = computed(() => {
  if (!props.channel.isOn) return 'Quiet for now'
  return props.channel.isPrivate ? 'Answers everything' : wayWords(props.channel.way)
})
</script>

<template>
  <li :class="{ off: !channel.isOn }">
    <button type="button" class="open" @click="emit('open')">
      <FaceDot :name="channel.agent" :title="agent?.displayName" :picture="agent?.picture" :size="50" />
      <span class="words">
        <strong>{{ name }}</strong>
        <span>{{ agent?.displayName ?? channel.agent }}</span>
        <span v-if="problem" class="problem">{{ problem }}</span>
        <span v-else class="way">{{ way }}</span>
      </span>
      <WayPicture v-if="!channel.isPrivate" class="picture" :way="channel.way" />
    </button>
    <input type="checkbox" role="switch" :checked="channel.isOn" :aria-label="`${name} is on`" @change="emit('turn', !channel.isOn)">
  </li>
</template>

<style scoped>
li {
  display: flex;
  align-items: center;
  gap: 6px;
  padding-right: 18px;
  border-radius: 20px;
  background: var(--card);
}

.open {
  display: flex;
  flex: 1;
  align-items: center;
  gap: 16px;
  min-width: 0;
  padding: 16px 12px 16px 18px;
  border: 0;
  border-radius: 20px;
  background: none;
  text-align: left;
}

.open:hover strong {
  text-decoration: underline;
  text-decoration-thickness: 2px;
  text-underline-offset: 4px;
}

.words {
  display: grid;
  flex: 1;
  min-width: 0;
}

.words > * {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

strong {
  font-size: 1.1rem;
  font-weight: 680;
}

.words span {
  color: var(--text-2);
}

.words .way {
  color: var(--text-3);
  font-size: var(--small);
}

.words .problem {
  color: var(--rose);
  font-size: var(--small);
  white-space: normal;
}

.off strong {
  color: var(--text-2);
}

.off .open :deep(.face),
.off .picture {
  opacity: 0.4;
}

.picture {
  margin-right: 8px;
}

input {
  flex: none;
  appearance: none;
  position: relative;
  width: 56px;
  height: 34px;
  margin: 0;
  border-radius: 17px;
  background: var(--line);
  cursor: pointer;
  transition: background-color 160ms;
}

input::before {
  content: "";
  position: absolute;
  top: 5px;
  left: 5px;
  width: 24px;
  height: 24px;
  border-radius: 50%;
  background: var(--text);
  transition: translate 200ms var(--ease);
}

input::after {
  content: "";
  position: absolute;
  inset: -8px;
}

input:checked {
  background: var(--mint);
}

input:checked::before {
  background: var(--ground);
  translate: 22px 0;
}

@media (max-width: 599px) {
  .picture {
    display: none;
  }

  li {
    padding-right: 14px;
  }

  .open {
    gap: 13px;
    padding: 14px 8px 14px 14px;
  }
}
</style>
