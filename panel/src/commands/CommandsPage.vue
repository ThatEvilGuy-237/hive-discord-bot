<script setup lang="ts">
import { computed, ref } from 'vue'
import { api } from '~/api.ts'
import EmptyNote from '~/parts/EmptyNote.vue'
import IconTile from '~/parts/IconTile.vue'
import PageHead from '~/parts/PageHead.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import TurnRow from '~/parts/TurnRow.vue'
import { useRemote, useWork } from '~/remote.ts'
import type { Command, Tool } from '~/shapes.ts'
import { bodyOf, commandLine, ruleOf, toolLine, toolName } from './commands.ts'
import CommandSheet from './CommandSheet.vue'
import ToolSheet from './ToolSheet.vue'

const SHOWN = 3
const { value: view, trouble, refresh } = useRemote('commands', api.commands, 'home')
const { trouble: turning, run } = useWork()
const openCommand = ref<string | null>(null)
const openTool = ref<string | null>(null)

const own = computed(() => view.value?.commands.filter((one) => !one.isAlwaysThere) ?? [])
const always = computed(() => view.value?.commands.filter((one) => one.isAlwaysThere) ?? [])
const command = computed(() => view.value?.commands.find((one) => one.name === openCommand.value))
const tool = computed(() => view.value?.tools.find((one) => one.name === openTool.value))
const alsoFor = computed(() => {
  const names = JSON.stringify(tool.value?.settings.map((one) => one.title))
  return (view.value?.tools ?? []).filter((one) => one.name !== openTool.value && JSON.stringify(one.settings.map((field) => field.title)) === names).map((one) => toolName(one.name))
})

async function turnCommand(one: Command, isOn: boolean) {
  await run(() => api.saveCommand(one.name, bodyOf(isOn, ruleOf(one))))
  await refresh()
}

async function turnTool(one: Tool, isOn: boolean) {
  await run(() => api.saveTool(one.name, isOn))
  await refresh()
}
</script>

<template>
  <div class="page">
    <PageHead title="Commands" line="Everything your own code adds. Switch it on or off, and set it up." />
    <TroubleNote v-if="trouble ?? turning" :words="(trouble ?? turning)!" />

    <template v-if="view">
      <section>
        <h2>What people type</h2>
        <EmptyNote v-if="own.length === 0" title="No command of your own yet" words="Every method with [Command] in the folder bot/Commands shows up here, with its settings." />
        <ul v-else>
          <TurnRow v-for="one in own" :key="one.name" :title="`/${one.name}`" :is-on="one.isOn" @open="openCommand = one.name" @turn="(isOn) => turnCommand(one, isOn)">
            <template #face><IconTile name="slash" /></template>
            <span class="wraps">{{ one.about }}</span>
            <span class="small wraps">{{ commandLine(one) }}</span>
            <template #aside><span v-if="one.options.length > 0" class="options"><i v-for="option in one.options.slice(0, SHOWN)" :key="option.name">{{ option.name }}</i></span></template>
          </TurnRow>
        </ul>
      </section>

      <section v-if="view.tools.length > 0">
        <h2>What your agents can do</h2>
        <ul>
          <TurnRow v-for="one in view.tools" :key="one.name" :title="toolName(one.name)" :is-on="one.isOn" @open="openTool = one.name" @turn="(isOn) => turnTool(one, isOn)">
            <template #face><IconTile name="tool" /></template>
            <span class="wraps">{{ one.about }}</span>
            <span class="small wraps">{{ toolLine(one) }}</span>
          </TurnRow>
        </ul>
      </section>

      <section>
        <h2>Always there</h2>
        <ul>
          <TurnRow v-for="one in always" :key="one.name" :title="`/${one.name}`" :can-turn="false" @open="openCommand = one.name">
            <template #face><IconTile name="slash" /></template>
            <span class="wraps">{{ one.about }}</span>
          </TurnRow>
        </ul>
      </section>

      <CommandSheet v-if="command" :key="command.name" :command="command" :available="view" @close="openCommand = null" @changed="refresh" />
      <ToolSheet v-if="tool" :key="tool.name" :tool="tool" :available="view" :also-for="alsoFor" @close="openTool = null" @changed="refresh" />
    </template>
  </div>
</template>

<style scoped>
.page {
  display: grid;
  gap: 26px;
}

h2 {
  margin-bottom: 12px;
  color: var(--color-text-dim);
}

ul {
  display: grid;
  gap: 10px;
}

.options {
  display: flex;
  gap: 6px;
}

.options i {
  padding: 4px 11px;
  border-radius: var(--r-1);
  background: var(--color-surface-hi);
  color: var(--color-text-dim);
  font-size: var(--font-size-sm);
  font-style: normal;
}
</style>
