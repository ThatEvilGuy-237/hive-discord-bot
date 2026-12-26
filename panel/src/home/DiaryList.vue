<script setup lang="ts">
import { computed } from 'vue'
import IconMark from '~/parts/IconMark.vue'
import MarkedText from '~/parts/MarkedText.vue'
import type { DiaryEntry } from '~/shapes.ts'
import { whenWords } from '~/words.ts'
import { gather, headOf, isSpeech, LOOKS, saysMore } from './diary.ts'

const props = defineProps<{ entries: DiaryEntry[] }>()

const lines = computed(() => gather(props.entries))
</script>

<template>
  <ol>
    <li v-for="line in lines" :key="line.entry.number" :class="LOOKS[line.entry.kind].tone">
      <span class="sign"><IconMark :name="LOOKS[line.entry.kind].icon" /></span>
      <div class="told">
        <h3>{{ headOf(line) }}</h3>
        <p class="where">
          <span v-if="line.entry.placeName">{{ line.entry.placeName }}</span>
          <time :datetime="line.entry.at">{{ whenWords(line.entry.at) }}</time>
        </p>
        <div v-if="saysMore(line.entry)" :class="isSpeech(line.entry) ? 'speech' : 'words'"><MarkedText class="short" :text="line.entry.text" quiet /></div>
      </div>
      <a v-if="line.entry.page" :href="line.entry.page" target="_blank" rel="noopener" title="See it in the Hive"><IconMark name="open" /><span class="only-heard">See it in the Hive</span></a>
    </li>
  </ol>
</template>

<style scoped>
ol {
  display: grid;
  gap: 22px;
}

li {
  display: grid;
  position: relative;
  grid-template-columns: auto minmax(0, 1fr);
  gap: 14px;
}

h3 {
  padding-right: 38px;
}

.sign {
  display: grid;
  place-items: center;
  width: 42px;
  height: 42px;
  border-radius: var(--r-face);
  background: var(--color-surface-hi);
  color: var(--color-text-dim);
}

.accent .sign {
  background: var(--color-accent-soft);
  color: var(--color-accent-text);
}

.ok .sign {
  background: var(--soft-ok);
  color: var(--color-ok);
}

.danger .sign {
  background: var(--soft-danger);
  color: var(--color-danger);
}

.still h3 {
  color: var(--color-text-dim);
  font-weight: 500;
}

.where {
  display: flex;
  flex-wrap: wrap;
  gap: 2px 12px;
  color: var(--color-muted);
  font-size: var(--font-size-sm);
}

li > a {
  position: absolute;
  top: -8px;
  right: -12px;
  display: grid;
  place-items: center;
  width: var(--tap);
  height: var(--tap);
  border-radius: 50%;
  color: var(--color-muted);
  font-size: var(--font-size-sm);
}

li > a:hover {
  background: var(--color-surface-hi);
  color: var(--color-fg);
}

.speech,
.words {
  margin-top: 8px;
}

.short {
  display: -webkit-box;
  overflow: hidden;
  -webkit-box-orient: vertical;
  -webkit-line-clamp: 4;
}

.speech {
  width: fit-content;
  max-width: 100%;
  padding: 10px 16px;
  border-radius: var(--r-tail) var(--r-3) var(--r-3);
  background: var(--color-surface-hi);
}

.words {
  color: var(--color-text-dim);
}
</style>
