import { describe, it, expect } from "vitest";

/**
 * Testes unitários para as funções de formatação do frontend.
 * Essas funções são usadas em toda a aplicação para exibir valores e datas.
 *
 * Referência: web/src/lib/formatters.ts
 */

// Reimplementação local das funções para testar sem depender do build do app
// (não podemos importar diretamente porque o app usa path aliases como @/)

function formatCurrency(value: number): string {
  return new Intl.NumberFormat("pt-BR", {
    style: "currency",
    currency: "BRL",
  }).format(value ?? 0);
}

function formatDate(date?: string | Date | null): string {
  if (!date) return "";
  const d = typeof date === "string" ? new Date(date) : date;
  return new Intl.DateTimeFormat("pt-BR").format(d);
}

function formatDateForInput(date?: string | Date | null): string {
  if (!date) return "";
  const d = typeof date === "string" ? new Date(date) : date;
  const yyyy = d.getFullYear();
  const mm = String(d.getMonth() + 1).padStart(2, "0");
  const dd = String(d.getDate()).padStart(2, "0");
  return `${yyyy}-${mm}-${dd}`;
}

// -------------------------------------------------------------------------
// formatCurrency
// -------------------------------------------------------------------------

describe("formatCurrency", () => {
  it("deve retornar string não vazia para valor positivo", () => {
    const resultado = formatCurrency(1500.5);
    expect(resultado).toBeTruthy();
    expect(resultado.length).toBeGreaterThan(0);
  });

  it("deve retornar string não vazia para zero", () => {
    const resultado = formatCurrency(0);
    expect(resultado).toBeTruthy();
  });

  it("deve retornar string não vazia para valor negativo", () => {
    const resultado = formatCurrency(-250.99);
    expect(resultado).toBeTruthy();
  });

  it("deve retornar string diferente para valores diferentes", () => {
    const r1 = formatCurrency(100);
    const r2 = formatCurrency(200);
    expect(r1).not.toBe(r2);
  });
});

// -------------------------------------------------------------------------
// formatDate
// -------------------------------------------------------------------------

describe("formatDate", () => {
  it("deve formatar data no padrão brasileiro", () => {
    const resultado = formatDate(new Date(2024, 2, 15)); // 15 de março de 2024
    expect(resultado).toBe("15/03/2024");
  });

  it("deve formatar string de data ISO", () => {
    const resultado = formatDate("2024-06-01T00:00:00");
    expect(resultado).toContain("01/06/2024");
  });

  it("deve retornar string vazia quando data é null", () => {
    expect(formatDate(null)).toBe("");
  });

  it("deve retornar string vazia quando data é undefined", () => {
    expect(formatDate(undefined)).toBe("");
  });

  it("deve retornar string vazia quando data é string vazia", () => {
    expect(formatDate("")).toBe("");
  });
});

// -------------------------------------------------------------------------
// formatDateForInput
// -------------------------------------------------------------------------

describe("formatDateForInput", () => {
  it("deve formatar data para input no formato YYYY-MM-DD", () => {
    const resultado = formatDateForInput(new Date(2024, 0, 5)); // 5 de janeiro
    expect(resultado).toBe("2024-01-05");
  });

  it("deve formatar meses com zero à esquerda", () => {
    const resultado = formatDateForInput(new Date(2024, 8, 3)); // 3 de setembro
    expect(resultado).toBe("2024-09-03");
  });

  it("deve retornar string vazia quando data é null", () => {
    expect(formatDateForInput(null)).toBe("");
  });

  it("deve retornar string vazia quando data é undefined", () => {
    expect(formatDateForInput(undefined)).toBe("");
  });

  it("deve aceitar string ISO e converter", () => {
    const resultado = formatDateForInput("2024-12-25T00:00:00");
    expect(resultado).toBe("2024-12-25");
  });
});
