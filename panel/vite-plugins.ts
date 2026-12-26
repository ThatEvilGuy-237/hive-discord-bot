import { createHash } from 'node:crypto'
import { readFileSync } from 'node:fs'
import { fileURLToPath } from 'node:url'
import type { Plugin } from 'vite'

const OFFLINE_PAGE = 'offline.html'
const ALWAYS = ['/icons/icon.svg']
const FILE = /\/assets\/[\w.-]+/g

const worker = fileURLToPath(new URL('./src/offline/worker.js', import.meta.url))

type Files = Record<string, { type: string; source?: string | Uint8Array }>

function textOf(files: Files, name: string): string {
  const source = files[name]?.source
  return typeof source === 'string' ? source : new TextDecoder().decode(source)
}

function partsOf(files: Files, page: string): string[] {
  const named = page.match(FILE) ?? []
  const inStyles = named.filter((name) => name.endsWith('.css')).flatMap((name) => textOf(files, name.slice(1)).match(FILE) ?? [])
  return [...new Set([`/${OFFLINE_PAGE}`, ...ALWAYS, ...named, ...inStyles])]
}

export function versionFile(build: string): Plugin {
  return {
    name: 'version-file',
    generateBundle() {
      this.emitFile({ type: 'asset', fileName: 'version.json', source: JSON.stringify({ build }) })
    },
  }
}

export function offlineWorker(): Plugin {
  return {
    name: 'offline-worker',
    generateBundle: {
      order: 'post',
      handler(_options, files) {
        const page = textOf(files, OFFLINE_PAGE)
        const parts = partsOf(files, page)
        const name = createHash('sha256').update(page).update(parts.join()).digest('hex').slice(0, 10)
        const source = readFileSync(worker, 'utf8').replace('__NAME__', name).replace('__PARTS__', JSON.stringify(parts))
        this.emitFile({ type: 'asset', fileName: 'sw.js', source })
      },
    },
  }
}
