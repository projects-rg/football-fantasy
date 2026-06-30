import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],

  server: {
    /*
      proxy: Forwards matching requests from the Vite dev server to another server.

      Why this matters:
      Your React app runs on http://localhost:5173
      Your API runs on http://localhost:5210

      Without the proxy, when React calls "/api/v1/players", the browser looks for that
      path on port 5173 — it doesn't exist. The browser also enforces CORS, which blocks
      cross-origin requests unless the server explicitly allows them.

      With the proxy, the Vite dev server intercepts any request starting with "/api"
      and forwards it to http://localhost:5210 on your behalf. The browser never
      sees a cross-origin request — it all looks like it came from localhost:5173.

      This only applies in development. In production, your React build is served by
      the same origin as the API, or you configure real CORS on the API.

      changeOrigin: true ensures the Host header in the forwarded request matches
      the target server (localhost:5210), not the original (localhost:5173).
    */
    proxy: {
      '/api': {
        target: 'http://localhost:5210',
        changeOrigin: true,
      },
      '/health': {
        target: 'http://localhost:5210',
        changeOrigin: true,
      },
    },
  },
})
