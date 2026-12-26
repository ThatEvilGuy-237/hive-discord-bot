import 'vue-router'

declare global {
  const __BUILD__: string
  const __DESIGN_KIT__: string
}

declare module 'vue-router' {
  interface RouteMeta {
    isOpen?: boolean
    isBare?: boolean
  }
}
