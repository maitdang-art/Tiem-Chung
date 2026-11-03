import path from 'node:path'
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// Backend chạy ở :5111 (dotnet run -lp http). Proxy để frontend gọi đường dẫn tương đối, không lo CORS.
const BACKEND = process.env.VITE_BACKEND_URL ?? 'http://localhost:5111'

export default defineConfig({
  plugins: [react()],
  resolve: { alias: { '@': path.resolve(__dirname, 'src') } },
  server: {
    port: 5173,
    proxy: {
      '/api': BACKEND,
      '/uploads': BACKEND,
      '/hubs': { target: BACKEND, ws: true },
    },
  },
})
