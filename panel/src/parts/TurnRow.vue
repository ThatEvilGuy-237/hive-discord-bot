<script setup lang="ts">
import SwitchBox from './SwitchBox.vue'

withDefaults(defineProps<{ title: string; isOn?: boolean; canTurn?: boolean }>(), { isOn: true, canTurn: true })
const emit = defineEmits<{ open: []; turn: [isOn: boolean] }>()
</script>

<template>
  <li :class="{ off: !isOn }">
    <button type="button" class="open" @click="emit('open')">
      <span class="face"><slot name="face" /></span>
      <span class="words">
        <strong>{{ title }}</strong>
        <slot />
      </span>
      <span class="aside"><slot name="aside" /></span>
    </button>
    <SwitchBox v-if="canTurn" :model-value="isOn" :label="`${title} is on`" @update:model-value="(now) => emit('turn', now)" />
  </li>
</template>

<style scoped>
li {
  display: flex;
  align-items: center;
  gap: 6px;
  padding-right: 18px;
  border-radius: var(--r-3);
  background: var(--color-surface);
}

.open {
  display: flex;
  flex: 1;
  align-items: center;
  gap: 16px;
  min-width: 0;
  padding: 16px 12px 16px 18px;
  border: 0;
  border-radius: var(--r-3);
  background: none;
  text-align: left;
}

.open:hover strong {
  text-decoration: underline;
  text-decoration-thickness: 2px;
  text-underline-offset: 4px;
}

.face {
  display: grid;
}

.words {
  display: grid;
  flex: 1;
  min-width: 0;
}

.words > *,
.words :slotted(*) {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

strong {
  font-size: 1.1rem;
  font-weight: 680;
}

.words :slotted(span) {
  color: var(--color-text-dim);
}

.words :slotted(.small) {
  color: var(--color-muted);
  font-size: var(--font-size-sm);
}

.words :slotted(.wraps) {
  display: -webkit-box;
  -webkit-box-orient: vertical;
  -webkit-line-clamp: 3;
  line-height: 1.4;
  white-space: normal;
}

.words :slotted(.problem) {
  color: var(--color-danger);
  font-size: var(--font-size-sm);
  white-space: normal;
}

.off strong {
  color: var(--color-text-dim);
}

.off .face,
.off .aside {
  opacity: 0.4;
}

.aside {
  margin-right: 8px;
}

@media (max-width: 599px) {
  .aside {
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
