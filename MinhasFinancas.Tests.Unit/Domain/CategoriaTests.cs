using FluentAssertions;
using MinhasFinancas.Domain.Entities;
using Xunit;

namespace MinhasFinancas.Tests.Unit.Domain;

/// <summary>
/// Testes unitários para a entidade Categoria.
/// Foco: regra de compatibilidade entre finalidade da categoria e tipo de transação.
/// </summary>
public class CategoriaTests
{
    // -------------------------------------------------------------------------
    // Categoria de Despesa
    // -------------------------------------------------------------------------

    [Fact]
    public void PermiteTipo_DeveRetornarTrue_QuandoCategoriaEhDespesaETipoEhDespesa()
    {
        var categoria = new Categoria
        {
            Descricao = "Alimentação",
            Finalidade = Categoria.EFinalidade.Despesa
        };

        categoria.PermiteTipo(Transacao.ETipo.Despesa).Should().BeTrue();
    }

    [Fact]
    public void PermiteTipo_DeveRetornarFalse_QuandoCategoriaEhDespesaETipoEhReceita()
    {
        var categoria = new Categoria
        {
            Descricao = "Alimentação",
            Finalidade = Categoria.EFinalidade.Despesa
        };

        categoria.PermiteTipo(Transacao.ETipo.Receita).Should().BeFalse();
    }

    // -------------------------------------------------------------------------
    // Categoria de Receita
    // -------------------------------------------------------------------------

    [Fact]
    public void PermiteTipo_DeveRetornarTrue_QuandoCategoriaEhReceitaETipoEhReceita()
    {
        var categoria = new Categoria
        {
            Descricao = "Salário",
            Finalidade = Categoria.EFinalidade.Receita
        };

        categoria.PermiteTipo(Transacao.ETipo.Receita).Should().BeTrue();
    }

    [Fact]
    public void PermiteTipo_DeveRetornarFalse_QuandoCategoriaEhReceitaETipoEhDespesa()
    {
        var categoria = new Categoria
        {
            Descricao = "Salário",
            Finalidade = Categoria.EFinalidade.Receita
        };

        categoria.PermiteTipo(Transacao.ETipo.Despesa).Should().BeFalse();
    }

    // -------------------------------------------------------------------------
    // Categoria Ambas
    // -------------------------------------------------------------------------

    [Fact]
    public void PermiteTipo_DeveRetornarTrue_QuandoCategoriaEhAmbasETipoEhDespesa()
    {
        var categoria = new Categoria
        {
            Descricao = "Investimentos",
            Finalidade = Categoria.EFinalidade.Ambas
        };

        categoria.PermiteTipo(Transacao.ETipo.Despesa).Should().BeTrue();
    }

    [Fact]
    public void PermiteTipo_DeveRetornarTrue_QuandoCategoriaEhAmbasETipoEhReceita()
    {
        var categoria = new Categoria
        {
            Descricao = "Investimentos",
            Finalidade = Categoria.EFinalidade.Ambas
        };

        categoria.PermiteTipo(Transacao.ETipo.Receita).Should().BeTrue();
    }
}
