import MARK from '../../../bot/mark.svg?raw'
import { api } from '../api.ts'
import { paint } from './paint.ts'

export { MARK }

interface AppIcon {
  name: string
  size: number
  share: number
  hasGround: boolean
}

const APP_ICONS: AppIcon[] = [
  { name: 'icon-192', size: 192, share: 1, hasGround: false },
  { name: 'icon-512', size: 512, share: 1, hasGround: false },
  { name: 'maskable-512', size: 512, share: 0.62, hasGround: true },
  { name: 'apple-touch-icon', size: 180, share: 0.72, hasGround: true },
]

const colourNow = (name: string, usual = '') => getComputedStyle(document.documentElement).getPropertyValue(name).trim() || usual

function stampOf(text: string): string {
  let stamp = 5381
  for (const sign of text) stamp = (stamp * 33 + sign.codePointAt(0)!) % 2 ** 40
  return stamp.toString(36)
}

function sized(mark: string, size: number): string {
  const { documentElement: root } = new DOMParser().parseFromString(mark, 'image/svg+xml')
  root.setAttribute('width', `${size}`)
  root.setAttribute('height', `${size}`)
  return new XMLSerializer().serializeToString(root)
}

async function draw(icon: AppIcon, mark: string, ground: string): Promise<string> {
  const canvas = document.createElement('canvas')
  canvas.width = canvas.height = icon.size
  const pen = canvas.getContext('2d')!
  if (icon.hasGround) {
    pen.fillStyle = ground
    pen.fillRect(0, 0, icon.size, icon.size)
  }
  const inside = Math.round(icon.size * icon.share)
  const edge = (icon.size - inside) / 2
  const picture = new Image()
  picture.src = `data:image/svg+xml,${encodeURIComponent(sized(mark, inside))}`
  await picture.decode()
  pen.drawImage(picture, edge, edge, inside, inside)
  return canvas.toDataURL('image/png').split(',')[1]!
}

export async function drawIcons(drawnFrom?: string) {
  const mark = paint(MARK, colourNow)
  const ground = colourNow('--color-bg')
  const from = stampOf(mark + ground)
  if (from === drawnFrom) return
  const pictures = await Promise.all(APP_ICONS.map(async (icon) => [icon.name, await draw(icon, mark, ground)] as const))
  await api.saveAppIcons({ from, pictures: Object.fromEntries(pictures) })
}
