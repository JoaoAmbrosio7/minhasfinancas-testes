import { defineConfig, devices } from "@playwright/test";

/**
 * Configuração do Playwright para testes E2E do Minhas Finanças.
 *
 * Pré-requisito: a aplicação deve estar rodando antes de executar os testes.
 * - Frontend: http://localhost:5173 (bun run dev)
 * - Backend:  http://localhost:5000 (dotnet run)
 */
export default defineConfig({
  testDir: "./tests",
  fullyParallel: false, // testes sequenciais para evitar conflito de dados
  forbidOnly: !!process.env.CI,
  retries: process.env.CI ? 1 : 0,
  workers: 1,
  reporter: [["html", { outputFolder: "playwright-report" }], ["list"]],

  use: {
    baseURL: "http://localhost:5173",
    trace: "on-first-retry",
    screenshot: "only-on-failure",
    video: "retain-on-failure",
    actionTimeout: 15_000,
    navigationTimeout: 30_000,
  },

  projects: [
    {
      name: "chromium",
      use: { ...devices["Desktop Chrome"] },
    },
  ],
});
