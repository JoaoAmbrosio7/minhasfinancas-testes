using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using MinhasFinancas.Application.DTOs;
using MinhasFinancas.Domain.Entities;
using MinhasFinancas.Tests.Integration.Support;
using Xunit;

namespace MinhasFinancas.Tests.Integration.Api;

/// <summary>
/// Testes de integração para o endpoint /api/v1/categorias.
/// </summary>
public class CategoriasIntegrationTests : IntegrationTestBase
{
    private const string BaseUrl = "/api/v1/categorias";

    [Fact]
    public async Task GetAll_DeveRetornar200_QuandoRequisicaoValida()
    {
        var response = await Client.GetAsync(BaseUrl);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Create_DeveRetornar201_QuandoCategoriaValida()
    {
        var dto = new CreateCategoriaDto
        {
            Descricao = "Alimentação",
            Finalidade = Categoria.EFinalidade.Despesa
        };

        var response = await Client.PostAsJsonAsync(BaseUrl, dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Create_DeveRetornarCategoriaComId_QuandoCriada()
    {
        var dto = new CreateCategoriaDto
        {
            Descricao = "Salário",
            Finalidade = Categoria.EFinalidade.Receita
        };

        var response = await Client.PostAsJsonAsync(BaseUrl, dto);
        var categoria = await response.Content.ReadFromJsonAsync<CategoriaDto>();

        categoria.Should().NotBeNull();
        categoria!.Id.Should().NotBeEmpty();
        categoria.Descricao.Should().Be("Salário");
        categoria.Finalidade.Should().Be(Categoria.EFinalidade.Receita);
    }

    [Fact]
    public async Task Create_DeveRetornar400_QuandoDescricaoVazia()
    {
        var dto = new CreateCategoriaDto
        {
            Descricao = "",
            Finalidade = Categoria.EFinalidade.Despesa
        };

        var response = await Client.PostAsJsonAsync(BaseUrl, dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetById_DeveRetornar404_QuandoCategoriaNaoExiste()
    {
        var response = await Client.GetAsync($"{BaseUrl}/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetById_DeveRetornarCategoria_QuandoExiste()
    {
        var criada = await CriarCategoria("Transporte", Categoria.EFinalidade.Despesa);

        var response = await Client.GetAsync($"{BaseUrl}/{criada.Id}");
        var resultado = await response.Content.ReadFromJsonAsync<CategoriaDto>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        resultado!.Descricao.Should().Be("Transporte");
    }

    // -------------------------------------------------------------------------
    // Helper
    // -------------------------------------------------------------------------

    private async Task<CategoriaDto> CriarCategoria(string descricao, Categoria.EFinalidade finalidade)
    {
        var dto = new CreateCategoriaDto { Descricao = descricao, Finalidade = finalidade };
        var response = await Client.PostAsJsonAsync(BaseUrl, dto);
        return (await response.Content.ReadFromJsonAsync<CategoriaDto>())!;
    }
}
