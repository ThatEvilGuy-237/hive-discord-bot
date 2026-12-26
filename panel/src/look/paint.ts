const PLACE = /var\((--color-[a-z0-9-]+)(?:\s*,\s*([^()]*))?\)/g

export type ColourOf = (name: `--color-${string}`, usual: string) => string

export const paint = (text: string, colourOf: ColourOf) => text.replaceAll(PLACE, (_all, name: `--color-${string}`, usual: string | undefined) => colourOf(name, usual ?? ''))
