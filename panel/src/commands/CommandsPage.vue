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
const openCommandName = ref<string | null>(null)
const openToolName = ref<string | null>(null)

const own = computed(() => view.value?.commands.filter((command) => !command.isAlwaysThere) ?? [])
const always = computed(() => view.value?.commands.filter((command) => command.isAlwaysThere) ?? [])
const openCommand = computed(() => view.value?.commands.find((command) => command.name === openCommandName.value))
const openTool = computed(() => view.value?.tools.find((tool) => tool.name === openToolName.value))
const alsoFor = computed(() => {
  const names = JSON.stringify(openTool.value?.settings.map((field) => field.title))
  return (view.value?.tools ?? []).filter((tool) => tool.name !== openToolName.value && JSON.stringify(tool.settings.map((field) => field.title)) === names).map((tool) => toolName(tool.name))
})

async function turnCommand(command: Command, isOn: boolean) {
  await run(() => api.saveCommand(command.name, bodyOf(isOn, ruleOf(command))))
  await refresh()
}

async function turnTool(tool: Tool, isOn: boolean) {
  await run(() => api.saveTool(tool.name, isOn))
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
          <TurnRow v-for="command in own" :key="command.name" :title="`/${command.name}`" :is-on="command.isOn" @open="openCommandName = command.name" @turn="(isOn) => turnCommand(command, isOn)">
            <template #face><IconTile name="slash" /></template>
            <span class="wraps">{{ command.about }}</span>
            <span class="small wraps">{{ commandLine(command) }}</span>
            <template #aside><span v-if="command.options.length > 0" class="options"><i v-for="option in command.options.slice(0, SHOWN)" :key="option.name">{{ option.name }}</i></span></template>
          </TurnRow>
        </ul>
      </section>

      <section v-if="view.tools.length > 0">
        <h2>What your agents can do</h2>
        <ul>
          <TurnRow v-for="tool in view.tools" :key="tool.name" :title="toolName(tool.name)" :is-on="tool.isOn" @open="openToolName = tool.name" @turn="(isOn) => turnTool(tool, isOn)">
            <template #face><IconTile name="tool" /></template>
            <span class="wraps">{{ tool.about }}</span>
            <span class="small wraps">{{ toolLine(tool) }}</span>
          </TurnRow>
        </ul>
      </section>

      <section>
        <h2>Always there</h2>
        <ul>
          <TurnRow v-for="command in always" :key="command.name" :title="`/${command.name}`" :can-turn="false" @open="openCommandName = command.name">
            <template #face><IconTile name="slash" /></template>
            <span class="wraps">{{ command.about }}</span>
          </TurnRow>
        </ul>
      </section>

      <CommandSheet v-if="openCommand" :key="openCommand.name" :command="openCommand" :available="view" @close="openCommandName = null" @changed="refresh" />
      <ToolSheet v-if="openTool" :key="openTool.name" :tool="openTool" :available="view" :also-for="alsoFor" @close="openToolName = null" @changed="refresh" />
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
