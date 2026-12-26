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

const router = useRouter()
const { query } = useRoute()
const password = ref('')
const { isBusy, trouble, run } = useWork()

async function signIn() {
  await run(async () => {
    await api.signIn(password.value)
    isNowSignedIn()
    await router.replace(typeof query.to === 'string' && query.to.startsWith('/') ? query.to : '/')
  })
}
</script>

<template>
  <BareFrame title="Your Discord bot" line="Sign in to see what it did.">
    <form @submit.prevent="signIn">
      <TextField v-model="password" label="Your password" name="current-password" type="password" autocomplete="current-password" required autofocus />
      <TroubleNote v-if="trouble" :words="trouble" />
      <PushButton type="submit" look="honey" :busy="isBusy" :disabled="!password">Sign in</PushButton>
    </form>
  </BareFrame>
</template>

<style scoped>
form {
  display: grid;
  gap: 20px;
}
</style>
