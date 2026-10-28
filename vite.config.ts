import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'
import { defineConfig } from 'vite'

export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: {
    // 같은 와이파이의 휴대폰에서 접속해 테스트하려면 필요
    host: true,
    port: 5173,
  },
})
