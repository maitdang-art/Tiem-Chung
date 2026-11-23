import path from 'node:path'
import react from '@vitejs/plugin-react'
import { defineConfig, loadEnv } from 'vite'

// Backend chạy ở :5111 (dotnet run -lp http). Proxy để frontend gọi đường dẫn tương đối, không lo CORS.
// Đổi địa chỉ backend: đặt VITE_BACKEND_URL trong .env.local (xem .env.example) hoặc biến môi trường.
export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), 'VITE_')
  const BACKEND = env.VITE_BACKEND_URL || 'http://localhost:5111'

  return {
    plugins: [react()],
    resolve: { alias: { '@': path.resolve(import.meta.dirname, 'src') } },
    server: {
      port: 5173,
      proxy: {
        '/api': BACKEND,
        '/uploads': BACKEND,
        '/hubs': { target: BACKEND, ws: true },
      },
    },
  }
})
