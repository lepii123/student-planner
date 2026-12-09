import path from 'node:path'
import tailwindcss from '@tailwindcss/vite'
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vitest/config'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react(), tailwindcss()],
  resolve: {
    // "@/..." = "src/..." (isto kao "paths" u tsconfigu; koriste ga i shadcn komponente).
    alias: { '@': path.resolve(import.meta.dirname, './src') },
  },
  server: {
    // Preglednik vidi frontend i API na istoj adresi (odluka D4): Vite prosljeđuje /api backendu,
    // pa kasnije kolačić za prijavu radi bez CORS-a.
    proxy: {
      '/api': 'http://localhost:5282',
    },
  },
  test: {
    // Testovi formatiranja vremena (UTC → lokalno) daju isti rezultat na svakom računalu.
    env: { TZ: 'Europe/Zagreb' },
  },
})
