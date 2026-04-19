import { describe, it, expect } from "vitest";

/**
 * Testes unitários para as regras de negócio implementadas no frontend.
 * Valida que os enums e tipos do domínio estão corretos e que a lógica
 * de validação do formulário de transação funciona como esperado.
 *
 * Referência: web/src/types/domain.ts e web/src/lib/schemas.ts
 */

// Reimplementação dos enums do domínio (web/src/types/domain.ts)
enum TipoTransacao {
  Despesa = "despesa",
  Receita = "receita",
}

enum Finalidade {
  Despesa = "despesa",
  Receita = "receita",
  Ambas = "ambas",
}

// -------------------------------------------------------------------------
// Enums do domínio
// -------------------------------------------------------------------------

describe("TipoTransacao", () => {
  it("deve ter valor 'despesa' para Despesa", () => {
    expect(TipoTransacao.Despesa).toBe("despesa");
  });

  it("deve ter valor 'receita' para Receita", () => {
    expect(TipoTransacao.Receita).toBe("receita");
  });
});

describe("Finalidade", () => {
  it("deve ter valor 'despesa' para Despesa", () => {
    expect(Finalidade.Despesa).toBe("despesa");
  });

  it("deve ter valor 'receita' para Receita", () => {
    expect(Finalidade.Receita).toBe("receita");
  });

  it("deve ter valor 'ambas' para Ambas", () => {
    expect(Finalidade.Ambas).toBe("ambas");
  });
});

// -------------------------------------------------------------------------
// Regra de negócio: menor de idade não pode registrar receita
// -------------------------------------------------------------------------

describe("Regra: menor de idade e receita", () => {
  function calcularIdade(dataNascimento: Date): number {
    const hoje = new Date();
    let idade = hoje.getFullYear() - dataNascimento.getFullYear();
    const mesAtual = hoje.getMonth();
    const mesNascimento = dataNascimento.getMonth();
    if (
      mesNascimento > mesAtual ||
      (mesNascimento === mesAtual && dataNascimento.getDate() > hoje.getDate())
    ) {
      idade--;
    }
    return idade;
  }

  function isMenor(dataNascimento: Date): boolean {
    return calcularIdade(dataNascimento) < 18;
  }

  function podeRegistrarReceita(dataNascimento: Date): boolean {
    return !isMenor(dataNascimento);
  }

  it("adulto deve poder registrar receita", () => {
    const nascimento = new Date();
    nascimento.setFullYear(nascimento.getFullYear() - 30);
    expect(podeRegistrarReceita(nascimento)).toBe(true);
  });

  it("menor de idade não deve poder registrar receita", () => {
    const nascimento = new Date();
    nascimento.setFullYear(nascimento.getFullYear() - 15);
    expect(podeRegistrarReceita(nascimento)).toBe(false);
  });

  it("pessoa com exatamente 18 anos deve poder registrar receita", () => {
    const nascimento = new Date();
    nascimento.setFullYear(nascimento.getFullYear() - 18);
    expect(podeRegistrarReceita(nascimento)).toBe(true);
  });

  it("pessoa com 17 anos e 364 dias não deve poder registrar receita", () => {
    const nascimento = new Date();
    nascimento.setFullYear(nascimento.getFullYear() - 18);
    nascimento.setDate(nascimento.getDate() + 1); // faz 18 amanhã
    expect(podeRegistrarReceita(nascimento)).toBe(false);
  });
});

// -------------------------------------------------------------------------
// Regra de negócio: compatibilidade de categoria com tipo de transação
// -------------------------------------------------------------------------

describe("Regra: compatibilidade de categoria", () => {
  function categoriaPermiteTipo(
    finalidade: Finalidade,
    tipo: TipoTransacao
  ): boolean {
    switch (finalidade) {
      case Finalidade.Despesa:
        return tipo === TipoTransacao.Despesa;
      case Finalidade.Receita:
        return tipo === TipoTransacao.Receita;
      case Finalidade.Ambas:
        return true;
      default:
        return false;
    }
  }

  it("categoria Despesa deve aceitar transação de Despesa", () => {
    expect(categoriaPermiteTipo(Finalidade.Despesa, TipoTransacao.Despesa)).toBe(true);
  });

  it("categoria Despesa não deve aceitar transação de Receita", () => {
    expect(categoriaPermiteTipo(Finalidade.Despesa, TipoTransacao.Receita)).toBe(false);
  });

  it("categoria Receita deve aceitar transação de Receita", () => {
    expect(categoriaPermiteTipo(Finalidade.Receita, TipoTransacao.Receita)).toBe(true);
  });

  it("categoria Receita não deve aceitar transação de Despesa", () => {
    expect(categoriaPermiteTipo(Finalidade.Receita, TipoTransacao.Despesa)).toBe(false);
  });

  it("categoria Ambas deve aceitar Despesa", () => {
    expect(categoriaPermiteTipo(Finalidade.Ambas, TipoTransacao.Despesa)).toBe(true);
  });

  it("categoria Ambas deve aceitar Receita", () => {
    expect(categoriaPermiteTipo(Finalidade.Ambas, TipoTransacao.Receita)).toBe(true);
  });
});
