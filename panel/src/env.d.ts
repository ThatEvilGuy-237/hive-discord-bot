import 'vue-router'

declare global {
  const __BUILD__: string
}

declare module 'vue-router' {
  interface RouteMeta {
    isOpen?: boolean
    isBare?: boolean
  }
}
