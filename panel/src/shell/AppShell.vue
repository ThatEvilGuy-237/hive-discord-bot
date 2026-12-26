<script setup lang="ts">
import { computed } from 'vue'
import { provideHome } from '~/home/home.ts'
import { discordState } from '~/home/state.ts'
import { onNews } from '~/live.ts'
import { keepUpToDate, wearAgain } from '~/look/wear.ts'
import BotMark from '~/parts/BotMark.vue'
import IconMark from '~/parts/IconMark.vue'
import type { IconName } from '~/parts/icons.ts'
import UpdateNote from './UpdateNote.vue'

const PLACES: { to: string; icon: IconName; title: string; isRare?: boolean }[] = [
  { to: '/', icon: 'home', title: 'Home' },
  { to: '/channels', icon: 'channel', title: 'Channels' },
  { to: '/commands', icon: 'command', title: 'Commands' },
  { to: '/agents', icon: 'agents', title: 'Agents' },
  { to: '/practice', icon: 'bubble', title: 'Practice' },
  { to: '/settings', icon: 'settings', title: 'Settings', isRare: true },
]

const { value: home } = provideHome()
const state = computed(() => (home.value ? discordState(home.value.discord) : null))
const wrong = computed(() => state.value?.state === 'bad' || Boolean(home.value?.hive.problem))

void keepUpToDate().catch(() => undefined)
onNews('look', wearAgain)
</script>

<template>
  <div class="shell">
    <a class="skip" href="#page">To the page</a>
    <nav aria-label="Pages">
      <RouterLink to="/" class="mark" tabindex="-1" aria-hidden="true">
        <BotMark :size="44" />
        <span class="name">{{ home?.discord.name ?? 'Your bot' }}</span>
      </RouterLink>
      <ul>
        <li v-for="place in PLACES" :key="place.to" :class="{ rare: place.isRare }">
          <RouterLink :to="place.to">
            <span class="spot"><IconMark :name="place.icon" /><i v-if="place.to === '/settings' && wrong" class="bad" /></span>
            {{ place.title }}
          </RouterLink>
        </li>
      </ul>
    </nav>
    <main id="page" tabindex="-1">
      <slot />
    </main>
    <UpdateNote />
  </div>
</template>

<style scoped>
.shell {
  display: grid;
  grid-template-columns: 236px minmax(0, 1fr);
  min-height: 100dvh;
}

.skip {
  position: fixed;
  z-index: 3;
  top: 10px;
  left: 10px;
  padding: 12px 18px;
  border-radius: var(--r-2);
  background: var(--color-accent);
  color: var(--color-on-accent);
  font-weight: 620;
  translate: 0 -80px;
}

.skip:focus-visible {
  translate: 0;
}

nav {
  position: sticky;
  top: 0;
  display: grid;
  align-content: start;
  gap: 26px;
  height: 100dvh;
  padding: 28px 16px;
}

.mark {
  display: flex;
  align-items: center;
  gap: 12px;
  min-width: 0;
  padding-inline: 8px;
  text-decoration: none;
}

.name {
  overflow: hidden;
  font-size: 1.2rem;
  font-weight: 700;
  text-overflow: ellipsis;
  white-space: nowrap;
}

ul {
  display: grid;
  gap: 6px;
}

li a {
  display: flex;
  align-items: center;
  gap: 14px;
  min-height: 52px;
  padding: 0 18px;
  border-radius: var(--r-2);
  color: var(--color-text-dim);
  font-weight: 560;
  text-decoration: none;
  transition: background-color 140ms;
}

li a:hover {
  background: var(--color-surface);
  color: var(--color-fg);
}

li a.router-link-exact-active {
  background: var(--color-surface-hi);
  color: var(--color-fg);
}

.spot {
  position: relative;
  display: grid;
}

.router-link-exact-active .spot {
  color: var(--color-accent-text);
}

.bad {
  position: absolute;
  top: -3px;
  right: -4px;
  width: 11px;
  height: 11px;
  border: 2px solid var(--color-bg);
  border-radius: 50%;
  background: var(--color-danger);
}

main {
  justify-self: center;
  width: 100%;
  max-width: 1120px;
  padding: 34px 36px 60px;
  outline: none;
}

@media (max-width: 899px) {
  .shell {
    display: block;
  }

  nav {
    position: fixed;
    z-index: 2;
    top: auto;
    right: 0;
    bottom: 0;
    left: 0;
    display: block;
    height: auto;
    padding: 6px 6px calc(6px + env(safe-area-inset-bottom));
    border-top: 1px solid var(--color-surface-hi);
    background: var(--color-bg);
  }

  .mark,
  .rare {
    display: none;
  }

  ul {
    grid-template-columns: repeat(5, minmax(0, 1fr));
    gap: 0;
  }

  li a {
    display: grid;
    gap: 3px;
    justify-items: center;
    align-content: center;
    min-height: 56px;
    padding: 0;
    font-size: 0.75rem;
  }

  li a.router-link-exact-active {
    background: none;
  }

  .spot {
    padding: 3px 16px;
    border-radius: var(--r-pill);
  }

  .router-link-exact-active .spot {
    background: var(--color-accent-soft);
  }

  main {
    max-width: none;
    padding: 22px 16px calc(96px + env(safe-area-inset-bottom));
  }
}
</style>
