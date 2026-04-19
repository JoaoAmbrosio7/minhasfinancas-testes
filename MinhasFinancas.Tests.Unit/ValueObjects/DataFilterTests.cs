using FluentAssertions;
using MinhasFinancas.Domain.ValueObjects;
using Xunit;

namespace MinhasFinancas.Tests.Unit.ValueObjects;

/// <summary>
/// Testes para o value object DataFilter.
/// Foco: normalização de período por mês/ano.
/// </summary>
public class DataFilterTests
{
    [Fact]
    public void Normalize_DeveCalcularDataInicioEFim_QuandoMesEAnoInformados()
    {
        var filtro = new DataFilter { Mes = 3, Ano = 2024 };

        var normalizado = filtro.Normalize();

        normalizado.DataInicio.Should().Be(new DateTime(2024, 3, 1));
        normalizado.DataFim.Should().Be(new DateTime(2024, 3, 31, 23, 59, 59, 999).AddTicks(9999));
    }

    [Fact]
    public void Normalize_DeveRetornarMesmoFiltro_QuandoMesOuAnoNaoInformados()
    {
        var filtro = new DataFilter { DataInicio = new DateTime(2024, 1, 1) };

        var normalizado = filtro.Normalize();

        normalizado.Should().Be(filtro);
    }

    [Fact]
    public void Normalize_DeveCalcularCorretamente_ParaMesesCom31Dias()
    {
        var filtro = new DataFilter { Mes = 1, Ano = 2024 };

        var normalizado = filtro.Normalize();

        normalizado.DataInicio.Should().Be(new DateTime(2024, 1, 1));
        normalizado.DataFim!.Value.Day.Should().Be(31);
    }

    [Fact]
    public void Normalize_DeveCalcularCorretamente_ParaFevereiro()
    {
        var filtro = new DataFilter { Mes = 2, Ano = 2024 }; // 2024 é bissexto

        var normalizado = filtro.Normalize();

        normalizado.DataInicio.Should().Be(new DateTime(2024, 2, 1));
        normalizado.DataFim!.Value.Month.Should().Be(2);
        normalizado.DataFim!.Value.Day.Should().Be(29); // bissexto
    }
}
