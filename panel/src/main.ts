import { createApp } from 'vue'
import App from './App.vue'
import './fonts/fonts.css'
import './design.css'
import './theme.css'
import './base.css'
import { tellBrowser } from './look/wear.ts'
import { router } from './router.ts'
import { listenForInstall } from './shell/install.ts'

tellBrowser()
listenForInstall()
createApp(App).use(router).mount('#app')
if (import.meta.env.PROD) void navigator.serviceWorker?.register('/sw.js').catch(() => undefined)
