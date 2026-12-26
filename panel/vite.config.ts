import { fileURLToPath } from 'node:url'
import { MADE_BY } from '@evil-ui/design'
import vue from '@vitejs/plugin-vue'
import { defineConfig } from 'vite'
import { designFile, offlineWorker, versionFile } from './vite-plugins.ts'

const BOT = process.env.BOT ?? 'http://127.0.0.1:8223'
const build = new Date().toISOString()
const place = (path: string) => fileURLToPath(new URL(path, import.meta.url))

export default defineConfig({
  plugins: [vue(), designFile(), versionFile(build), offlineWorker()],
  define: { __BUILD__: JSON.stringify(build), __DESIGN_KIT__: JSON.stringify(MADE_BY) },
  resolve: { alias: { '~': place('./src') } },
  server: { host: '127.0.0.1', port: 8224, strictPort: true, proxy: { '/api': BOT, '/design.css': BOT, '/icons': BOT, '/manifest.webmanifest': BOT }, fs: { allow: ['..'] } },
  build: {
    target: 'es2023',
    assetsInlineLimit: 0,
    modulePreload: { polyfill: false },
    rollupOptions: { input: [place('./index.html'), place('./offline.html')] },
  },
})
