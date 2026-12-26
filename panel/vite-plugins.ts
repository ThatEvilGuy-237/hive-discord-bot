import { createHash } from 'node:crypto'
import { readFileSync, writeFileSync } from 'node:fs'
import { fileURLToPath } from 'node:url'
import { cssOf, designFrom, tokensOf } from '@evil-ui/design'
import type { Plugin } from 'vite'
import { paint } from './src/look/paint.ts'

const OFFLINE_PAGE = 'offline.html'
const ALWAYS = ['/icons/icon.svg', '/design.css']
const FILE = /\/assets\/[\w.-]+/g

const place = (path: string) => fileURLToPath(new URL(path, import.meta.url))
const worker = place('./src/offline/worker.js')
const choices = place('../bot/design.json')
const mark = place('../bot/mark.svg')
const manifest = place('./src/manifest.json')
const styles = place('./src/design.css')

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

const chosen = () => designFrom(JSON.parse(readFileSync(choices, 'utf8')))
const writeDesign = () => writeFileSync(styles, cssOf(chosen()))

function withUsualColours(path: string): string {
  const tokens = tokensOf(chosen())
  return paint(readFileSync(path, 'utf8'), (name, usual) => `var(${name}, ${tokens[name] ?? usual})`)
}

export function designFile(): Plugin {
  return {
    name: 'design-file',
    configResolved: writeDesign,
    transformIndexHtml: (page) => paint(page, (name, usual) => tokensOf(chosen())[name] ?? usual),
    generateBundle() {
      this.emitFile({ type: 'asset', fileName: 'icons/icon.svg', source: withUsualColours(mark) })
      this.emitFile({ type: 'asset', fileName: 'manifest.webmanifest', source: withUsualColours(manifest) })
    },
    configureServer({ watcher }) {
      watcher.add(choices)
      watcher.on('change', (path) => {
        if (path === choices) writeDesign()
      })
    },
  }
}
