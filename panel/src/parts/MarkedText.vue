<script setup lang="ts">
import { computed } from 'vue'
import { piecesOf } from './markup.ts'

const TAGS = { plain: 'span', strong: 'strong', em: 'em', code: 'code', link: 'a' } as const

const props = defineProps<{ text: string; quiet?: boolean }>()
const pieces = computed(() => piecesOf(props.text).map((piece) => (piece.to && !props.quiet ? { ...piece, tag: TAGS.link, more: { href: piece.to, target: '_blank', rel: 'noopener' } } : { ...piece, tag: piece.to ? TAGS.plain : TAGS[piece.kind], more: {} })))
</script>

<template>
  <p><component :is="piece.tag" v-for="(piece, at) in pieces" :key="at" v-bind="piece.more">{{ piece.text }}</component></p>
</template>

<style scoped>
p {
  overflow-wrap: anywhere;
  white-space: pre-line;
}

strong {
  font-weight: 680;
}

code {
  padding: 1px 6px;
  border-radius: var(--r-tail);
  background: color-mix(in srgb, currentColor 14%, transparent);
  font-family: var(--font-mono);
  font-size: 0.92em;
}

a {
  text-underline-offset: 3px;
}
</style>
