<script setup lang="ts">
import { designFrom } from '@evil-ui/design'
import { computed } from 'vue'
import { api } from '~/api.ts'
import DesignScene from '~/look/DesignScene.vue'
import { USUAL } from '~/look/look.ts'
import { titleOf } from '~/look/names.ts'
import CardBox from '~/parts/CardBox.vue'
import PushButton from '~/parts/PushButton.vue'
import { useRemote } from '~/remote.ts'

const { value: look } = useRemote('look', api.look, 'look')
const design = computed(() => (look.value?.design ? designFrom(look.value.design) : USUAL))
</script>

<template>
  <CardBox title="Its look">
    <div class="now">
      <DesignScene class="scene" :design="design" />
      <div>
        <p>{{ titleOf(design) }}</p>
        <PushButton to="/look" icon="look">Change the look</PushButton>
      </div>
    </div>
  </CardBox>
</template>

<style scoped>
.now {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 16px 22px;
}

.scene {
  flex: 0 1 210px;
  border-radius: var(--r-3);
}

p {
  margin-bottom: 10px;
  font-weight: 620;
}
</style>
