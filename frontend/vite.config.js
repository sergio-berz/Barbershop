import process from 'node:process'
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

const proxy = {
  '/api': process.env.BARBERSHOP_API_URL || 'http://127.0.0.1:5080',
}

export default defineConfig({
  plugins: [react()],
  server: { host: '127.0.0.1', port: 5173, strictPort: true, proxy },
  preview: { proxy },
})
