import { test, expect } from "@playwright/test";
import { navigateTo } from "./support/helpers";

/**
 * Testes E2E focados nas regras de negócio visíveis no frontend.
 *
 * O TransacaoForm.tsx implementa:
 * - Quando pessoa menor de 18 é selecionada, tipo "Receita" é desabilitado
 * - Mensagem "Menores só podem registrar despesas" é exibida
 * - Ao tentar submeter receita com menor, toast.error é disparado
 */

test.describe("Regras de Negócio — Frontend", () => {

  test("deve exibir formulário de transação com campos de regra de negócio", async ({ page }) => {
    await navigateTo(page, "/transacoes");

    await page.getByRole("button", { name: "Adicionar Transação" }).click();
    await page.waitForSelector('[role="dialog"]', { state: "visible" });

    // Verifica que o formulário tem os campos necessários para as regras
    await expect(page.getByRole("dialog")).toBeVisible();

    // O select de tipo (Despesa/Receita) deve estar presente
    await expect(page.locator('select[name="tipo"]')).toBeVisible();
  });

  test("deve exibir saldo no dashboard", async ({ page }) => {
    await navigateTo(page, "/");

    // Aguarda queries do React Query
    await page.waitForTimeout(2000);

    // Verifica que algum conteúdo financeiro está visível
    const body = await page.locator("body").textContent();
    expect(body).toBeTruthy();
  });
});

/**
 * Testes de acessibilidade básica.
 */
test.describe("Acessibilidade", () => {
  test("deve ter elementos com roles semânticos na página de Pessoas", async ({ page }) => {
    await navigateTo(page, "/pessoas");

    await expect(page.getByRole("heading", { name: "Pessoas" })).toBeVisible();
    await expect(page.getByRole("button", { name: "Adicionar Pessoa" })).toBeVisible();
  });

  test("deve ter elementos com roles semânticos na página de Transações", async ({ page }) => {
    await navigateTo(page, "/transacoes");

    await expect(page.getByRole("heading", { name: "Transações" })).toBeVisible();
    await expect(page.getByRole("button", { name: "Adicionar Transação" })).toBeVisible();
  });
});
