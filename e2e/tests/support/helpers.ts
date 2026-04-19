import { Page } from "@playwright/test";

/**
 * Helpers reutilizáveis para os testes E2E.
 */

/**
 * Navega para uma rota e aguarda a página carregar.
 */
export async function navigateTo(page: Page, path: string) {
  await page.goto(path, { timeout: 30000 });
  await page.waitForLoadState("domcontentloaded");
}

/**
 * Abre o dialog de criação clicando no botão com o texto informado.
 */
export async function openDialog(page: Page, buttonText: string) {
  await page.getByRole("button", { name: buttonText }).click();
  await page.waitForSelector('[role="dialog"]', { state: "visible" });
}

/**
 * Fecha o dialog clicando em Cancelar.
 */
export async function closeDialog(page: Page) {
  await page.getByRole("button", { name: "Cancelar" }).click();
}

/**
 * Aguarda um toast de sucesso aparecer na tela.
 */
export async function waitForSuccessToast(page: Page) {
  await page.waitForSelector('[role="status"]', { timeout: 5000 });
}

/**
 * Formata uma data para o formato esperado pelo input date (YYYY-MM-DD).
 */
export function toInputDate(date: Date): string {
  return date.toISOString().split("T")[0];
}

/**
 * Retorna uma data de nascimento de adulto (30 anos atrás).
 */
export function dataNascimentoAdulto(): string {
  const d = new Date();
  d.setFullYear(d.getFullYear() - 30);
  return toInputDate(d);
}

/**
 * Retorna uma data de nascimento de menor (15 anos atrás).
 */
export function dataNascimentoMenor(): string {
  const d = new Date();
  d.setFullYear(d.getFullYear() - 15);
  return toInputDate(d);
}
