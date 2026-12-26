<script setup lang="ts">
import { computed } from 'vue'
import { RouterLink } from 'vue-router'
import IconMark from './IconMark.vue'
import type { IconName } from './icons.ts'

const props = withDefaults(
  defineProps<{ look?: 'main' | 'plain' | 'quiet' | 'danger'; icon?: IconName; busy?: boolean; disabled?: boolean; to?: string; href?: string; type?: 'button' | 'submit' }>(),
  { look: 'plain', type: 'button' },
)

const what = computed(() => (props.to ? RouterLink : props.href ? 'a' : 'button'))
const given = computed(() => {
  if (props.to) return { to: props.to }
  if (props.href) return { href: props.href, target: '_blank', rel: 'noopener' }
  return { type: props.type, disabled: props.disabled || props.busy }
})
</script>

<template>
  <component :is="what" v-bind="given" class="push" :class="look" :aria-busy="busy || undefined">
    <span v-if="busy" class="dots" aria-hidden="true"><i /><i /><i /></span>
    <IconMark v-else-if="icon" :name="icon" />
    <slot />
  </component>
</template>

<style scoped>
.push {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 9px;
  min-height: var(--tap);
  padding: 8px 20px;
  border: 0;
  border-radius: var(--r-2);
  background: var(--color-surface-hi);
  color: var(--color-fg);
  font-weight: 620;
  line-height: 1.2;
  text-align: center;
  text-decoration: none;
  transition: background-color 140ms, translate 140ms var(--ease);
}

.push:hover:not(:disabled) {
  background: var(--color-border);
}

.push:active:not(:disabled) {
  translate: 0 2px;
}

.push:disabled {
  opacity: 0.5;
  cursor: default;
}

.push[aria-busy="true"] {
  opacity: 1;
}

.main {
  background: var(--color-accent);
  color: var(--color-on-accent);
}

.main:hover:not(:disabled) {
  background: var(--color-accent-hi);
}

.quiet {
  padding-inline: 14px;
  background: none;
  color: var(--color-text-dim);
}

.quiet:hover:not(:disabled) {
  background: var(--color-surface-hi);
  color: var(--color-fg);
}

.danger {
  background: var(--soft-danger);
  color: var(--color-danger);
}

.danger:hover:not(:disabled) {
  background: var(--color-danger);
  color: var(--color-bg);
}

.dots {
  display: inline-flex;
  gap: 4px;
  align-items: center;
  height: 1.45em;
}

.dots i {
  width: 6px;
  height: 6px;
  border-radius: 50%;
  background: currentColor;
  animation: hop 900ms infinite;
}

.dots i:nth-child(2) {
  animation-delay: 130ms;
}

.dots i:nth-child(3) {
  animation-delay: 260ms;
}

@keyframes hop {
  0%,
  60%,
  100% {
    translate: 0;
  }

  30% {
    translate: 0 -5px;
  }
}
</style>
