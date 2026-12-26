export interface Piece {
  kind: 'plain' | 'strong' | 'em' | 'code' | 'link'
  text: string
  to?: string
}

const MARKS =
  /\[(?<link>[^\]\n]+)\]\((?<to>https?:\/\/[^\s)]+)\)|\*\*(?<strong>(?!\s)[^*\n]+(?<!\s))\*\*|\*(?<em>(?!\s)[^*\n]+(?<!\s))\*|(?<![\p{L}\p{N}_])_(?<under>[^_\n]+)_(?![\p{L}\p{N}_])|`(?<code>[^`\n]+)`/gu

function pieceOf({ link, to, strong, em, under, code }: Record<string, string | undefined>): Piece {
  if (link) return { kind: 'link', text: link, to }
  if (strong) return { kind: 'strong', text: strong }
  if (code) return { kind: 'code', text: code }
  return { kind: 'em', text: em ?? under ?? '' }
}

export function piecesOf(text: string): Piece[] {
  const pieces: Piece[] = []
  let at = 0
  for (const found of text.matchAll(MARKS)) {
    if (found.index > at) pieces.push({ kind: 'plain', text: text.slice(at, found.index) })
    pieces.push(pieceOf(found.groups ?? {}))
    at = found.index + found[0].length
  }
  if (at < text.length) pieces.push({ kind: 'plain', text: text.slice(at) })
  return pieces
}
