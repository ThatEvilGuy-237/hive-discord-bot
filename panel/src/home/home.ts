import { inject, provide, type InjectionKey } from 'vue'
import { api } from '~/api.ts'
import { useRemote } from '~/remote.ts'

const make = () => useRemote('home', api.home, 'home')

const KEY: InjectionKey<ReturnType<typeof make>> = Symbol('home')

export function provideHome() {
  const home = make()
  provide(KEY, home)
  return home
}

export function useHome() {
  const home = inject(KEY)
  if (!home) throw new Error('Only pages inside the shell know the home view.')
  return home
}
