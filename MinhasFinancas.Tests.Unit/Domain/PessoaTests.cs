using FluentAssertions;
using MinhasFinancas.Domain.Entities;
using Xunit;

namespace MinhasFinancas.Tests.Unit.Domain;

/// <summary>
/// Testes unitários para a entidade Pessoa.
/// Foco: regras de negócio de idade e maioridade.
/// </summary>
public class PessoaTests
{
    // -------------------------------------------------------------------------
    // Cálculo de idade
    // -------------------------------------------------------------------------

    [Fact]
    public void Idade_DeveSerCalculadaCorretamente_QuandoAniversarioJaPassouEsteAno()
    {
        var hoje = DateTime.Today;
        var nascimento = hoje.AddYears(-30).AddDays(-1); // fez 30 anos ontem
        var pessoa = new Pessoa { Nome = "Teste", DataNascimento = nascimento };

        pessoa.Idade.Should().Be(30);
    }

    [Fact]
    public void Idade_DeveSerCalculadaCorretamente_QuandoAniversarioAindaNaoPassouEsteAno()
    {
        var hoje = DateTime.Today;
        var nascimento = hoje.AddYears(-30).AddDays(1); // faz 30 anos amanhã
        var pessoa = new Pessoa { Nome = "Teste", DataNascimento = nascimento };

        pessoa.Idade.Should().Be(29);
    }

    [Fact]
    public void Idade_DeveSerZero_QuandoPessoaNasceuHoje()
    {
        var pessoa = new Pessoa { Nome = "Bebê", DataNascimento = DateTime.Today };

        pessoa.Idade.Should().Be(0);
    }

    // -------------------------------------------------------------------------
    // Maioridade
    // -------------------------------------------------------------------------

    [Fact]
    public void EhMaiorDeIdade_DeveRetornarTrue_QuandoPessoaTem18AnosOuMais()
    {
        var pessoa = new Pessoa
        {
            Nome = "Adulto",
            DataNascimento = DateTime.Today.AddYears(-18).AddDays(-1)
        };

        pessoa.EhMaiorDeIdade().Should().BeTrue();
    }

    [Fact]
    public void EhMaiorDeIdade_DeveRetornarFalse_QuandoPessoaTemMenos18Anos()
    {
        var pessoa = new Pessoa
        {
            Nome = "Menor",
            DataNascimento = DateTime.Today.AddYears(-17)
        };

        pessoa.EhMaiorDeIdade().Should().BeFalse();
    }

    [Fact]
    public void EhMaiorDeIdade_DeveRetornarFalse_QuandoPessoaTem17Anos()
    {
        var pessoa = new Pessoa
        {
            Nome = "Quase adulto",
            DataNascimento = DateTime.Today.AddYears(-17).AddDays(-100)
        };

        pessoa.EhMaiorDeIdade().Should().BeFalse();
    }

    [Fact]
    public void EhMaiorDeIdade_DeveRetornarTrue_QuandoPessoaFaz18AnosHoje()
    {
        // Aniversário de 18 anos é hoje — deve ser considerado maior de idade
        var pessoa = new Pessoa
        {
            Nome = "Aniversariante",
            DataNascimento = DateTime.Today.AddYears(-18)
        };

        pessoa.EhMaiorDeIdade().Should().BeTrue();
    }
}
