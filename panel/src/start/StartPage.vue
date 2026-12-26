<script setup lang="ts">
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { api } from '~/api.ts'
import PushButton from '~/parts/PushButton.vue'
import TextField from '~/parts/TextField.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import { useWork } from '~/remote.ts'
import { isNowSignedIn } from '~/session.ts'
import BareFrame from './BareFrame.vue'

const SHORTEST = 10

const router = useRouter()
const code = useRoute().hash.slice(1)
const password = ref('')
const { isBusy, trouble, run } = useWork()

async function begin() {
  await run(async () => {
    await api.begin(code, password.value)
    isNowSignedIn()
    await router.replace('/setup?new=1')
  })
}
</script>

<template>
  <BareFrame title="Hello! Choose a password" line="Only you can open this panel with it." :steps="4" :step="1">
    <TroubleNote v-if="!code" words="Open the link that the bot printed when it started. It holds a code that only you can see." />
    <form v-else @submit.prevent="begin">
      <TextField v-model="password" label="Your password" name="new-password" type="password" autocomplete="new-password" :hint="`At least ${SHORTEST} characters.`" required autofocus />
      <TroubleNote v-if="trouble" :words="trouble" />
      <PushButton type="submit" look="honey" :busy="isBusy" :disabled="password.length < SHORTEST">Go on</PushButton>
    </form>
  </BareFrame>
</template>

<style scoped>
form {
  display: grid;
  gap: 20px;
}
</style>
