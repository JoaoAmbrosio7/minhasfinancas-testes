import { test, expect } from "@playwright/test";
import { navigateTo, openDialog, dataNascimentoAdulto } from "./support/helpers";

/**
 * Testes E2E para o CRUD de Pessoas.
 */

test.describe("Pessoas", () => {
  test.beforeEach(async ({ page }) => {
    await navigateTo(page, "/pessoas");
  });

  test("deve exibir a tabela de pessoas", async ({ page }) => {
    await expect(page.getByRole("heading", { name: "Pessoas" })).toBeVisible();
    await expect(page.getByRole("button", { name: "Adicionar Pessoa" })).toBeVisible();
  });

  test("deve abrir o dialog ao clicar em Adicionar Pessoa", async ({ page }) => {
    await openDialog(page, "Adicionar Pessoa");

    await expect(page.getByRole("dialog")).toBeVisible();
  });

  test("deve fechar o dialog ao clicar em Cancelar", async ({ page }) => {
    await openDialog(page, "Adicionar Pessoa");
    await page.getByRole("button", { name: "Cancelar" }).click();

    await expect(page.getByRole("dialog")).not.toBeVisible();
  });

  test("deve preencher formulário de pessoa e clicar em Salvar", async ({ page }) => {
    const nome = `Teste E2E ${Date.now()}`;

    await openDialog(page, "Adicionar Pessoa");

    await page.getByPlaceholder("Digite o nome").fill(nome);
    await page.locator('input[name="dataNascimento"]').fill(dataNascimentoAdulto());
    await page.getByRole("button", { name: "Salvar" }).click();

    // Aguarda feedback — toast ou dialog fecha
    await page.waitForTimeout(3000);
  });

  test("deve exibir erro de validação quando nome está vazio", async ({ page }) => {
    await openDialog(page, "Adicionar Pessoa");

    // Tenta salvar sem preencher
    await page.getByRole("button", { name: "Salvar" }).click();

    // Zod mostra "Nome é obrigatório"
    await expect(
      page.locator("text=obrigatório").or(page.locator("text=obrigatória"))
    ).toBeVisible({ timeout: 5000 });
  });

  test("não deve aceitar data de nascimento no futuro", async ({ page }) => {
    await openDialog(page, "Adicionar Pessoa");

    await page.getByPlaceholder("Digite o nome").fill("Futuro");

    const futuro = new Date();
    futuro.setFullYear(futuro.getFullYear() + 1);
    const dataFuturo = futuro.toISOString().split("T")[0];

    await page.locator('input[name="dataNascimento"]').fill(dataFuturo);
    await page.getByRole("button", { name: "Salvar" }).click();

    // O dialog deve continuar aberto ou mostrar erro
    await page.waitForTimeout(2000);
    const dialogStillOpen = await page.getByRole("dialog").isVisible();
    const hasError = await page.locator("text=futuro").or(page.locator("text=erro")).isVisible();

    expect(dialogStillOpen || hasError).toBeTruthy();
  });
});
