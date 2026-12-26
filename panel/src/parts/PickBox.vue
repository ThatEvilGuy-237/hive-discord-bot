<script setup lang="ts">
import IconMark from './IconMark.vue'
</script>

<template>
  <span class="pick"><slot /><IconMark name="down" /></span>
</template>

<style scoped>
.pick {
  position: relative;
  display: block;
}

.pick :slotted(select) {
  appearance: none;
  width: 100%;
  padding-right: 44px;
  text-overflow: ellipsis;
}

svg {
  position: absolute;
  top: 50%;
  right: 13px;
  width: 20px;
  height: 20px;
  translate: 0 -50%;
  color: var(--color-text-dim);
  pointer-events: none;
}
</style>
