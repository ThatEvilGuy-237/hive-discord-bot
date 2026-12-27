<script setup lang="ts">
import { computed, ref, useId, useTemplateRef } from 'vue'
import { useRouter } from 'vue-router'
import PushButton from '~/parts/PushButton.vue'
import SheetDialog from '~/parts/SheetDialog.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import { useWork } from '~/remote.ts'
import type { AvailableChoices, Draft, Field } from '~/shapes.ts'
import FieldList from './FieldList.vue'
import { changesOf, draftOf } from './fields.ts'

const props = defineProps<{ title: string; about?: string; fields: Field[]; available: AvailableChoices; save?: (changes: Draft) => Promise<unknown>; isMoreChanged?: boolean; tryAt?: string }>()
const emit = defineEmits<{ close: []; changed: [] }>()

const TRY = 'try'
const router = useRouter()
const form = useId()
const sheet = useTemplateRef('sheet')
const draft = ref(draftOf(props.fields))
const { isBusy, trouble, run } = useWork()

const changes = computed(() => changesOf(props.fields, draft.value))
const isChanged = computed(() => props.isMoreChanged || Object.keys(changes.value).length > 0)

async function finish(event: Event) {
  const isTry = (event as SubmitEvent).submitter?.getAttribute('value') === TRY
  const isSaved = !isChanged.value || (await run(async () => {
    await props.save?.(changes.value)
    return true
  }))
  if (!isSaved) return
  if (isChanged.value) emit('changed')
  if (isTry && props.tryAt) await router.push(props.tryAt)
  else sheet.value?.shut()
}
</script>

<template>
  <SheetDialog ref="sheet" :title="title" @close="emit('close')">
    <p v-if="about" class="about">{{ about }}</p>
    <slot />
    <form :id="form" @submit.prevent="finish">
      <FieldList v-model="draft" :fields="fields" :available="available" />
      <slot name="more" />
      <TroubleNote v-if="trouble" :words="trouble" />
    </form>
    <template v-if="save || tryAt" #foot>
      <PushButton v-if="save" type="submit" look="main" :form="form" :busy="isBusy" :disabled="!isChanged">Save</PushButton>
      <PushButton v-if="tryAt" type="submit" :look="save ? 'quiet' : 'main'" icon="bubble" :form="form" :value="TRY">{{ isChanged ? 'Save and try it' : 'Try it' }}</PushButton>
    </template>
  </SheetDialog>
</template>

<style scoped>
.about {
  color: var(--color-text-dim);
}

form {
  display: grid;
  gap: 26px;
}
</style>
