import { createRouter, createWebHistory } from 'vue-router'
import { onSignedOut } from './api.ts'
import HomePage from './home/HomePage.vue'
import { isNowSignedOut, readSession } from './session.ts'

const NAME = 'Your Discord bot'

export const router = createRouter({
  history: createWebHistory(),
  scrollBehavior: (_to, _from, before) => before ?? { top: 0 },
  routes: [
    { path: '/', name: 'Home', component: HomePage },
    { path: '/channels', name: 'Channels', component: () => import('./channels/ChannelsPage.vue') },
    { path: '/commands', name: 'Commands', component: () => import('./commands/CommandsPage.vue') },
    { path: '/agents', name: 'Agents', component: () => import('./agents/AgentsPage.vue') },
    { path: '/practice', name: 'Practice', component: () => import('./practice/PracticePage.vue') },
    { path: '/settings', name: 'Settings', component: () => import('./settings/SettingsPage.vue') },
    { path: '/look', name: 'Its look', component: () => import('./look/LookPage.vue') },
    { path: '/setup', name: 'Set up', component: () => import('./start/SetupPage.vue'), meta: { isBare: true } },
    { path: '/start', name: 'Start', component: () => import('./start/StartPage.vue'), meta: { isOpen: true, isBare: true } },
    { path: '/sign-in', name: 'Sign in', component: () => import('./start/SignInPage.vue'), meta: { isOpen: true, isBare: true } },
    { path: '/:lost(.*)*', redirect: '/' },
  ],
})

router.beforeEach(async (to) => {
  const session = await readSession().catch(() => null)
  if (!session) return true
  if (session.isNew) return to.path === '/start' ? true : { path: '/start', hash: to.hash }
  if (!session.isSignedIn) return to.path === '/sign-in' ? true : { path: '/sign-in', query: to.path === '/' ? {} : { to: to.path } }
  return to.meta.isOpen ? '/' : true
})

router.afterEach((to) => {
  document.title = `${String(to.name)} · ${NAME}`
})

onSignedOut(() => {
  isNowSignedOut()
  if (!router.currentRoute.value.meta.isOpen) void router.replace('/sign-in')
})
