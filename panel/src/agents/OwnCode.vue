<script setup lang="ts">
import CardBox from '~/parts/CardBox.vue'
import IconMark from '~/parts/IconMark.vue'
import type { AgentsView } from '~/shapes.ts'

defineProps<{ view: AgentsView }>()

const wordsOf = (tool: string) => {
  const plain = tool.replaceAll('_', ' ')
  return plain.charAt(0).toUpperCase() + plain.slice(1)
}
</script>

<template>
  <CardBox title="What your own code adds">
    <ul>
      <li v-for="tool in view.tools" :key="tool.name">
        <IconMark name="tool" />
        <div>
          <h3>{{ wordsOf(tool.name) }}</h3>
          <p>{{ tool.about }} {{ tool.onlyFor.length > 0 ? `Only for ${tool.onlyFor.join(', ')}.` : 'Every agent can use it.' }}</p>
        </div>
      </li>
      <li v-for="command in view.commands" :key="command.name">
        <span class="slash" aria-hidden="true">/</span>
        <div>
          <h3>/{{ command.name }}</h3>
          <p>{{ command.about }}</p>
        </div>
      </li>
    </ul>
  </CardBox>
</template>

<style scoped>
ul {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(min(100%, 330px), 1fr));
  gap: 18px 26px;
}

li {
  display: grid;
  grid-template-columns: 24px minmax(0, 1fr);
  gap: 13px;
}

svg {
  color: var(--text-3);
}

.slash {
  color: var(--text-3);
  font-size: 1.35rem;
  font-weight: 700;
  line-height: 1.1;
  text-align: center;
}

p {
  color: var(--text-2);
  font-size: var(--small);
}
</style>
