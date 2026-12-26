import { createApp } from 'vue'
import App from './App.vue'
import './theme.css'
import './base.css'
import { router } from './router.ts'
import { listenForInstall } from './shell/install.ts'

listenForInstall()
createApp(App).use(router).mount('#app')
if (import.meta.env.PROD) void navigator.serviceWorker?.register('/sw.js').catch(() => undefined)
