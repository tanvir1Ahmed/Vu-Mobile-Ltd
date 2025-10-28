import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// https://vitejs.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      // Dev proxy to avoid CORS while working locally against ASP.NET backend
      '/api': {
        target: 'http://localhost:5125',
        changeOrigin: true,
        secure: false, // allow self-signed dev certs (safe for local dev only)
      },
    },
  },
})
