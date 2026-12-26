<script setup lang="ts">
import { CORNERS, designFrom, isSameDesign, TEXT, type Design } from '@evil-ui/design'
import { computed, onBeforeUnmount, ref } from 'vue'
import { api } from '~/api.ts'
import CardBox from '~/parts/CardBox.vue'
import PageHead from '~/parts/PageHead.vue'
import PushButton from '~/parts/PushButton.vue'
import RadioList from '~/parts/RadioList.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import { useRemote, useWork } from '~/remote.ts'
import ColourField from './ColourField.vue'
import DesignChoice from './DesignChoice.vue'
import DesignFile from './DesignFile.vue'
import { keep, takeOff, tryOn, USUAL } from './look.ts'
import { fontChoices, movedIn } from './names.ts'
import RangeField from './RangeField.vue'

const MODES: { value: Design['mode']; title: string }[] = [
  { value: 'dark', title: 'Dark' },
  { value: 'light', title: 'Light' },
]

const { value: look, trouble } = useRemote('look', api.look)
const { isBusy, trouble: refused, run } = useWork()
const draft = ref<Design | null>(null)
const isSaved = ref(false)

const kept = computed(() => (look.value?.design ? designFrom(look.value.design) : USUAL))
const design = computed({
  get: () => draft.value ?? kept.value,
  set: (next) => {
    draft.value = next
    isSaved.value = false
    tryOn(next)
  },
})
const isChanged = computed(() => !isSameDesign(design.value, kept.value))
const isUsual = computed(() => isSameDesign(design.value, USUAL))
const moved = computed(() => movedIn(design.value))

const part = <Name extends keyof Design>(name: Name) => computed({ get: () => design.value[name], set: (value) => (design.value = { ...design.value, [name]: value }) })
const mode = part('mode')
const accent = part('accent')
const surface = part('surface')
const font = part('font')
const corners = part('corners')
const text = part('text')

function neverMind() {
  draft.value = null
  takeOff()
}

async function save() {
  const fresh = await run(() => keep(design.value))
  if (!fresh) return
  look.value = fresh
  draft.value = null
  isSaved.value = true
}

onBeforeUnmount(takeOff)
</script>

<template>
  <div class="page">
    <PageHead title="Its look" line="Choose a design, or make your own. Everybody who opens this panel sees it." :back="{ to: '/settings', title: 'Settings' }" />
    <TroubleNote v-if="trouble ?? refused" :words="(trouble ?? refused)!" />
    <template v-if="look">
      <DesignChoice v-model="design" />

      <CardBox title="Make it your own">
        <template v-if="!isUsual" #aside><button type="button" class="back" @click="design = USUAL">Back to the first look</button></template>
        <div class="fields">
          <RadioList v-model="mode" class="mode" label="Dark or light?" :choices="MODES" />
          <ColourField v-model="accent" label="The colour to press" :hint="moved.words" />
          <ColourField v-model="surface" label="The colour of the cards" :hint="moved.cards" />
          <RangeField v-model="corners" label="Corners" :limits="CORNERS" from="Square" to="Round" />
          <RangeField v-model="text" label="Text" :limits="TEXT" from="Small" to="Big" />
          <RadioList v-model="font" class="font" label="Letters" :choices="fontChoices(design.font)" />
        </div>
      </CardBox>
      <DesignFile :design="design" />

      <div v-if="isChanged || isSaved" class="bar">
        <template v-if="isChanged">
          <p class="trying">You are trying it on.</p>
          <PushButton look="main" :busy="isBusy" @click="save">Save</PushButton>
          <PushButton look="quiet" @click="neverMind">Never mind</PushButton>
        </template>
        <p v-else role="status">Saved. This is how it looks for everybody now.</p>
      </div>
    </template>
  </div>
</template>

<style scoped>
.page {
  display: grid;
  gap: 24px;
}

.fields {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(min(100%, 340px), 1fr));
  gap: 26px 36px;
}

.mode,
.font {
  grid-column: 1 / -1;
}

.mode :deep(.all) {
  grid-template-columns: repeat(2, minmax(0, 240px));
}

.font :deep(.all) {
  grid-template-columns: repeat(auto-fill, minmax(min(100%, 180px), 1fr));
}

.back {
  min-height: var(--tap);
  margin-block: -12px;
  border: 0;
  background: none;
  color: var(--color-text-dim);
  font-size: var(--font-size-sm);
  text-decoration: underline;
  text-underline-offset: 3px;
}

.bar {
  position: sticky;
  z-index: 1;
  bottom: 20px;
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 8px;
  min-height: 72px;
  padding: 12px 12px 12px 22px;
  border-radius: var(--r-4);
  background: var(--color-surface-hi);
  box-shadow: var(--shadow-2);
}

.bar p {
  flex: 1;
  min-width: 9rem;
  font-weight: 620;
}

@media (max-width: 899px) {
  .bar {
    bottom: calc(80px + env(safe-area-inset-bottom));
  }
}

@media (max-width: 519px) {
  .bar:has(.trying) {
    padding-left: 12px;
  }

  .bar .trying {
    position: absolute;
    width: 1px;
    height: 1px;
    min-width: 0;
    overflow: hidden;
    clip-path: inset(50%);
  }

  .bar button {
    flex: 1;
  }
}
</style>
