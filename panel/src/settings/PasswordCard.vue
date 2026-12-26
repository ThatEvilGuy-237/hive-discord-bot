<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { api } from '~/api.ts'
import ButtonRow from '~/parts/ButtonRow.vue'
import CardBox from '~/parts/CardBox.vue'
import PushButton from '~/parts/PushButton.vue'
import TextField from '~/parts/TextField.vue'
import TroubleNote from '~/parts/TroubleNote.vue'
import { useWork } from '~/remote.ts'
import { isNowSignedOut } from '~/session.ts'

const router = useRouter()
const { isBusy, trouble, run } = useWork()
const isChanging = ref(false)
const isDone = ref(false)
const old = ref('')
const fresh = ref('')

async function change() {
  await run(async () => {
    await api.changePassword(old.value, fresh.value)
    isDone.value = true
    isChanging.value = false
    old.value = ''
    fresh.value = ''
  })
}

async function leave() {
  await run(api.signOut)
  isNowSignedOut()
  await router.replace('/sign-in')
}
</script>

<template>
  <CardBox title="You">
    <form v-if="isChanging" @submit.prevent="change">
      <TextField v-model="old" label="Your password now" name="current-password" type="password" autocomplete="current-password" required />
      <TextField v-model="fresh" label="The new one" name="new-password" type="password" autocomplete="new-password" hint="At least 10 characters. Every other browser has to sign in again." required />
      <TroubleNote v-if="trouble" :words="trouble" />
      <ButtonRow>
        <PushButton type="submit" look="main" :busy="isBusy" :disabled="!old || fresh.length < 10">Change it</PushButton>
        <PushButton look="quiet" @click="isChanging = false">Not now</PushButton>
      </ButtonRow>
    </form>
    <template v-else>
      <p v-if="isDone" role="status">Your new password counts from now on.</p>
      <ButtonRow>
        <PushButton icon="lock" @click="isChanging = true">Change the password</PushButton>
        <PushButton look="quiet" icon="out" @click="leave">Sign out</PushButton>
      </ButtonRow>
    </template>
  </CardBox>
</template>

<style scoped>
form {
  display: grid;
  gap: 20px;
}

p {
  color: var(--color-ok);
}
</style>
