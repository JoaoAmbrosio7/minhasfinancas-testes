import { test, expect } from "@playwright/test";
import { navigateTo, openDialog } from "./support/helpers";

/**
 * Testes E2E para o cadastro de Categorias.
 */

test.describe("Categorias", () => {
  test.beforeEach(async ({ page }) => {
    await navigateTo(page, "/categorias");
  });

  test("deve exibir a página de categorias com botão de adicionar", async ({ page }) => {
    await expect(page.getByRole("heading", { name: "Categorias" })).toBeVisible();
    await expect(page.getByRole("button", { name: "Adicionar Categoria" })).toBeVisible();
  });

  test("deve abrir o dialog de nova categoria", async ({ page }) => {
    await openDialog(page, "Adicionar Categoria");

    await expect(page.getByRole("dialog")).toBeVisible();
  });

  test("deve fechar o dialog ao cancelar", async ({ page }) => {
    await openDialog(page, "Adicionar Categoria");
    await page.getByRole("button", { name: "Cancelar" }).click();

    await expect(page.getByRole("dialog")).not.toBeVisible();
  });

  test("deve preencher formulário de categoria e clicar em Salvar", async ({ page }) => {
    const descricao = `Categoria E2E ${Date.now()}`;

    await openDialog(page, "Adicionar Categoria");

    await page.getByPlaceholder("Digite a descrição").fill(descricao);

    // O select de finalidade é um <select> nativo, não um combobox
    await page.locator("select").selectOption("despesa");

    await page.getByRole("button", { name: "Salvar" }).click();

    // Aguarda feedback — toast de sucesso ou dialog fecha
    await page.waitForTimeout(3000);
  });

  test("deve exibir mensagem de validação quando descrição está vazia", async ({ page }) => {
    await openDialog(page, "Adicionar Categoria");

    // Tenta salvar sem preencher
    await page.getByRole("button", { name: "Salvar" }).click();

    // A validação do Zod mostra "Descrição é obrigatória"
    await expect(
      page.locator("text=obrigatória").or(page.locator("text=obrigatório"))
    ).toBeVisible({ timeout: 5000 });
  });
});
