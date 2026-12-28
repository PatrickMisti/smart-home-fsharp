import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

// Backend aus src/Api (launchSettings: http://localhost:5111)
const apiTarget = process.env.API_URL ?? "http://localhost:5111";

// The proxy keeps the browser connection open when the backend stops,
// so an event stream would never notice the disconnect.
const closeWithBackend = (proxy) =>
  proxy.on("proxyRes", (backendResponse, _request, response) =>
    backendResponse.on("close", () => response.end()),
  );

export default defineConfig({
  plugins: [react()],
  server: {
    port: 8080,
    proxy: {
      "/api": { target: apiTarget, changeOrigin: true, configure: closeWithBackend },
    },
    watch: { ignored: ["**/*.fs"] },
  },
  build: {
    outDir: "dist",
    emptyOutDir: true,
  },
});
