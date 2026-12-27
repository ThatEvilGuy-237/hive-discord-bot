<script setup lang="ts">
import { computed, ref, useId, useTemplateRef, watch } from 'vue'
import FieldFrame from '~/parts/FieldFrame.vue'
import PickBox from '~/parts/PickBox.vue'
import type { Field } from '~/shapes.ts'
import { rangeWords, secondsIn, unitOf, UNITS } from './fields.ts'

const props = defineProps<{ field: Field }>()
const seconds = defineModel<number | null>({ required: true })

const id = useId()
const box = useTemplateRef('box')
const unit = ref(unitOf(seconds.value ?? props.field.least ?? 0))
const range = computed(() => rangeWords(props.field))
let mine = seconds.value
const amount = computed({
  get: () => (seconds.value === null ? '' : Number((seconds.value / secondsIn(unit.value)).toFixed(4))),
  set: (now: number | '') => {
    mine = now === '' ? null : now * secondsIn(unit.value)
    seconds.value = mine
  },
})
const isInRange = computed(() => seconds.value === null || (seconds.value >= (props.field.least ?? 0) && seconds.value <= (props.field.most ?? Infinity)))

function use(next: Event) {
  const before = amount.value
  unit.value = (next.target as HTMLSelectElement).value as typeof unit.value
  amount.value = before
}

watch(seconds, (now) => {
  if (now !== null && now !== mine) unit.value = unitOf(now)
})
watch(isInRange, (isRight) => box.value?.setCustomValidity(isRight ? '' : `${range.value}, please.`), { flush: 'post' })
</script>

<template>
  <FieldFrame :label="field.title" :of="id" :hint="field.hint">
    <template #aside><slot name="aside" /></template>
    <div class="line">
      <input :id="id" ref="box" v-model="amount" class="box" type="number" inputmode="decimal" min="0" step="any" :required="!field.mayBeEmpty" :aria-describedby="`${id}-range`">
      <PickBox class="unit">
        <select class="box" :value="unit" :aria-label="`${field.title}: seconds, minutes, hours or days`" @change="use">
          <option v-for="known in UNITS" :key="known.name" :value="known.name">{{ known.name }}{{ amount === 1 ? '' : 's' }}</option>
        </select>
      </PickBox>
      <span :id="`${id}-range`" class="range">{{ range }}</span>
    </div>
  </FieldFrame>
</template>

<style scoped>
.line {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 7px 10px;
}

input.box {
  flex: none;
  width: 110px;
}

.unit {
  flex: none;
  width: 140px;
}

.range {
  color: var(--color-text-dim);
  font-size: var(--font-size-sm);
}
</style>
