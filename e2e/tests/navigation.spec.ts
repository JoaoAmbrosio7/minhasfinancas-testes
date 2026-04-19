import { test, expect } from "@playwright/test";
import { navigateTo } from "./support/helpers";

/**
 * Testes de navegação — verifica se as páginas principais carregam corretamente.
 * São os testes mais simples e servem como smoke test da aplicação.
 */

test.describe("Navegação", () => {
  test("deve carregar a página inicial (Dashboard)", async ({ page }) => {
    await navigateTo(page, "/");

    // O título da página é "web" (definido no index.html)
    await expect(page).toHaveTitle("web");
    await expect(page.locator("body")).not.toBeEmpty();
  });

  test("deve navegar para a página de Pessoas", async ({ page }) => {
    await navigateTo(page, "/pessoas");

    await expect(page.getByRole("heading", { name: "Pessoas" })).toBeVisible();
  });

  test("deve navegar para a página de Categorias", async ({ page }) => {
    await navigateTo(page, "/categorias");

    await expect(page.getByRole("heading", { name: "Categorias" })).toBeVisible();
  });

  test("deve navegar para a página de Transações", async ({ page }) => {
    await navigateTo(page, "/transacoes");

    await expect(page.getByRole("heading", { name: "Transações" })).toBeVisible();
  });

  test("deve navegar para a página de Relatórios/Totais", async ({ page }) => {
    await navigateTo(page, "/totais");

    await expect(page.locator("body")).not.toBeEmpty();
  });
});
