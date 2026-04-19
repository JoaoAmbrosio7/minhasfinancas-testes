using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using MinhasFinancas.Application.DTOs;
using MinhasFinancas.Tests.Integration.Support;
using Xunit;

namespace MinhasFinancas.Tests.Integration.Api;

/// <summary>
/// Testes de integração para o endpoint /api/v1/pessoas.
/// Testa o fluxo completo: HTTP → Controller → Service → Repository → Banco.
/// </summary>
public class PessoasIntegrationTests : IntegrationTestBase
{
    private const string BaseUrl = "/api/v1/pessoas";

    // -------------------------------------------------------------------------
    // GET /api/v1/pessoas
    // -------------------------------------------------------------------------

    [Fact]
    public async Task GetAll_DeveRetornar200_QuandoRequisicaoValida()
    {
        var response = await Client.GetAsync(BaseUrl);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetAll_DeveRetornarListaVazia_QuandoNaoHaPessoas()
    {
        var response = await Client.GetAsync(BaseUrl);
        var resultado = await response.Content.ReadFromJsonAsync<PagedResultDto<PessoaDto>>();

        resultado.Should().NotBeNull();
        resultado!.TotalCount.Should().Be(0);
    }

    // -------------------------------------------------------------------------
    // POST /api/v1/pessoas
    // -------------------------------------------------------------------------

    [Fact]
    public async Task Create_DeveRetornar201_QuandoDadosValidos()
    {
        var dto = new CreatePessoaDto
        {
            Nome = "Ana Paula",
            DataNascimento = new DateTime(1992, 8, 20)
        };

        var response = await Client.PostAsJsonAsync(BaseUrl, dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Create_DeveRetornarPessoaCriada_ComIdGerado()
    {
        var dto = new CreatePessoaDto
        {
            Nome = "Carlos Eduardo",
            DataNascimento = new DateTime(1988, 3, 15)
        };

        var response = await Client.PostAsJsonAsync(BaseUrl, dto);
        var pessoa = await response.Content.ReadFromJsonAsync<PessoaDto>();

        pessoa.Should().NotBeNull();
        pessoa!.Id.Should().NotBeEmpty();
        pessoa.Nome.Should().Be("Carlos Eduardo");
    }

    [Fact]
    public async Task Create_DeveRetornar400_QuandoNomeVazio()
    {
        var dto = new CreatePessoaDto
        {
            Nome = "",
            DataNascimento = new DateTime(1990, 1, 1)
        };

        var response = await Client.PostAsJsonAsync(BaseUrl, dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_DeveRetornar400_QuandoDataNascimentoNoFuturo()
    {
        var dto = new CreatePessoaDto
        {
            Nome = "Futuro",
            DataNascimento = DateTime.Today.AddDays(1)
        };

        var response = await Client.PostAsJsonAsync(BaseUrl, dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    // -------------------------------------------------------------------------
    // GET /api/v1/pessoas/{id}
    // -------------------------------------------------------------------------

    [Fact]
    public async Task GetById_DeveRetornar200_QuandoPessoaExiste()
    {
        var criado = await CriarPessoa("Teste GetById", new DateTime(1985, 5, 10));

        var response = await Client.GetAsync($"{BaseUrl}/{criado.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetById_DeveRetornar404_QuandoPessoaNaoExiste()
    {
        var response = await Client.GetAsync($"{BaseUrl}/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // -------------------------------------------------------------------------
    // PUT /api/v1/pessoas/{id}
    // -------------------------------------------------------------------------

    [Fact]
    public async Task Update_DeveRetornar204_QuandoDadosValidos()
    {
        var criado = await CriarPessoa("Nome Original", new DateTime(1990, 1, 1));

        var dto = new UpdatePessoaDto
        {
            Nome = "Nome Atualizado",
            DataNascimento = new DateTime(1990, 1, 1)
        };

        var response = await Client.PutAsJsonAsync($"{BaseUrl}/{criado.Id}", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Update_DeveRetornar404_QuandoPessoaNaoExiste()
    {
        var dto = new UpdatePessoaDto
        {
            Nome = "Qualquer",
            DataNascimento = new DateTime(1990, 1, 1)
        };

        var response = await Client.PutAsJsonAsync($"{BaseUrl}/{Guid.NewGuid()}", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // -------------------------------------------------------------------------
    // DELETE /api/v1/pessoas/{id}
    // -------------------------------------------------------------------------

    [Fact]
    public async Task Delete_DeveRetornar204_QuandoPessoaExiste()
    {
        var criado = await CriarPessoa("Para Deletar", new DateTime(1995, 6, 20));

        var response = await Client.DeleteAsync($"{BaseUrl}/{criado.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Delete_DeveFazerPessoaDesaparecer_AposExclusao()
    {
        var criado = await CriarPessoa("Vai Sumir", new DateTime(1995, 6, 20));

        await Client.DeleteAsync($"{BaseUrl}/{criado.Id}");

        var response = await Client.GetAsync($"{BaseUrl}/{criado.Id}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // -------------------------------------------------------------------------
    // Helper
    // -------------------------------------------------------------------------

    private async Task<PessoaDto> CriarPessoa(string nome, DateTime dataNascimento)
    {
        var dto = new CreatePessoaDto { Nome = nome, DataNascimento = dataNascimento };
        var response = await Client.PostAsJsonAsync(BaseUrl, dto);
        return (await response.Content.ReadFromJsonAsync<PessoaDto>())!;
    }
}

/// <summary>DTO auxiliar para deserializar resultado paginado.</summary>
public class PagedResultDto<T>
{
    public IEnumerable<T> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
