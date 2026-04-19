using FluentAssertions;
using MinhasFinancas.Domain.Entities;
using Xunit;

namespace MinhasFinancas.Tests.Unit.Domain;

/// <summary>
/// Testes unitários para a entidade Transacao.
///
/// NOTA: As propriedades Categoria e Pessoa possuem setter 'internal', o que impede
/// que projetos externos (como este de testes) as atribuam diretamente.
/// Isso limita a testabilidade das regras de negócio da entidade sem modificar o código.
/// As regras de compatibilidade de categoria e restrição de menor de idade são cobertas
/// indiretamente via CategoriaTests e PessoaTests, e documentadas em bugs/BUG-001.md.
///
/// Os testes abaixo cobrem o que é acessível externamente.
/// </summary>
public class TransacaoTests
{
    // -------------------------------------------------------------------------
    // Valores padrão da entidade
    // -------------------------------------------------------------------------

    [Fact]
    public void Transacao_DeveTerDataPadrao_QuandoCriada()
    {
        var transacao = new Transacao
        {
            Descricao = "Teste",
            Valor = 100m,
            Tipo = Transacao.ETipo.Despesa
        };

        transacao.Data.Should().Be(DateTime.Today);
    }

    [Fact]
    public void Transacao_DevePermitirAtribuirData_QuandoInformada()
    {
        var data = new DateTime(2024, 6, 15);
        var transacao = new Transacao
        {
            Descricao = "Teste",
            Valor = 50m,
            Tipo = Transacao.ETipo.Receita,
            Data = data
        };

        transacao.Data.Should().Be(data);
    }

    [Fact]
    public void Transacao_DevePermitirTipoDespesa()
    {
        var transacao = new Transacao
        {
            Descricao = "Compra",
            Valor = 200m,
            Tipo = Transacao.ETipo.Despesa
        };

        transacao.Tipo.Should().Be(Transacao.ETipo.Despesa);
    }

    [Fact]
    public void Transacao_DevePermitirTipoReceita()
    {
        var transacao = new Transacao
        {
            Descricao = "Salário",
            Valor = 3000m,
            Tipo = Transacao.ETipo.Receita
        };

        transacao.Tipo.Should().Be(Transacao.ETipo.Receita);
    }

    [Fact]
    public void Transacao_DeveTerCategoriaNull_QuandoNaoAssociada()
    {
        var transacao = new Transacao
        {
            Descricao = "Teste",
            Valor = 10m,
            Tipo = Transacao.ETipo.Despesa
        };

        transacao.Categoria.Should().BeNull();
    }

    [Fact]
    public void Transacao_DeveTerPessoaNull_QuandoNaoAssociada()
    {
        var transacao = new Transacao
        {
            Descricao = "Teste",
            Valor = 10m,
            Tipo = Transacao.ETipo.Despesa
        };

        transacao.Pessoa.Should().BeNull();
    }

    // -------------------------------------------------------------------------
    // Regras de negócio testadas indiretamente via Categoria e Pessoa
    // (setter internal impede acesso externo — ver bugs/BUG-001.md)
    // -------------------------------------------------------------------------

    [Fact]
    public void RegraDeNegocio_CategoriaDevePermitirTipoCompativel()
    {
        // Testa a regra via Categoria.PermiteTipo() diretamente,
        // já que o setter interno de Transacao.Categoria não é acessível externamente.
        var categoriaDespesa = new Categoria
        {
            Descricao = "Alimentação",
            Finalidade = Categoria.EFinalidade.Despesa
        };

        categoriaDespesa.PermiteTipo(Transacao.ETipo.Despesa).Should().BeTrue();
        categoriaDespesa.PermiteTipo(Transacao.ETipo.Receita).Should().BeFalse();
    }

    [Fact]
    public void RegraDeNegocio_MenorDeIdadeNaoPodeRegistrarReceita()
    {
        // Testa a regra via Pessoa.EhMaiorDeIdade() diretamente,
        // já que o setter interno de Transacao.Pessoa não é acessível externamente.
        var menor = new Pessoa
        {
            Nome = "Menor",
            DataNascimento = DateTime.Today.AddYears(-15)
        };

        menor.EhMaiorDeIdade().Should().BeFalse(
            "menores de 18 anos não devem poder registrar receitas");
    }
}
