using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using MinhasFinancas.Application.DTOs;
using MinhasFinancas.Domain.Entities;
using MinhasFinancas.Tests.Integration.Support;
using Xunit;

namespace MinhasFinancas.Tests.Integration.Api;

/// <summary>
/// Testes de integração para o endpoint /api/v1/transacoes.
/// Aqui cobrimos as regras de negócio que não puderam ser testadas nos unitários
/// por causa do setter 'internal' (ver BUG-001.md).
/// </summary>
public class TransacoesIntegrationTests : IntegrationTestBase
{
    private const string BaseUrl = "/api/v1/transacoes";

    // -------------------------------------------------------------------------
    // GET /api/v1/transacoes
    // -------------------------------------------------------------------------

    [Fact]
    public async Task GetAll_DeveRetornar200_QuandoRequisicaoValida()
    {
        var response = await Client.GetAsync(BaseUrl);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    // -------------------------------------------------------------------------
    // POST — fluxo feliz
    // -------------------------------------------------------------------------

    [Fact]
    public async Task Create_DeveRetornar201_QuandoDadosValidos()
    {
        var (categoriaId, pessoaId) = await CriarPreRequisitos(
            Categoria.EFinalidade.Despesa,
            adultoBorn: new DateTime(1990, 1, 1));

        var dto = new CreateTransacaoDto
        {
            Descricao = "Compra no mercado",
            Valor = 150m,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = categoriaId,
            PessoaId = pessoaId,
            Data = DateTime.Today
        };

        var response = await Client.PostAsJsonAsync(BaseUrl, dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Create_DeveRetornarTransacaoComId_QuandoCriada()
    {
        var (categoriaId, pessoaId) = await CriarPreRequisitos(
            Categoria.EFinalidade.Receita,
            adultoBorn: new DateTime(1985, 5, 15));

        var dto = new CreateTransacaoDto
        {
            Descricao = "Salário mensal",
            Valor = 3000m,
            Tipo = Transacao.ETipo.Receita,
            CategoriaId = categoriaId,
            PessoaId = pessoaId,
            Data = DateTime.Today
        };

        var response = await Client.PostAsJsonAsync(BaseUrl, dto);
        var transacao = await response.Content.ReadFromJsonAsync<TransacaoDto>();

        transacao.Should().NotBeNull();
        transacao!.Id.Should().NotBeEmpty();
        transacao.Valor.Should().Be(3000m);
    }

    // -------------------------------------------------------------------------
    // REGRA DE NEGÓCIO 1: Categoria incompatível com tipo de transação
    // -------------------------------------------------------------------------

    [Fact]
    public async Task Create_DeveRetornar500_QuandoCategoriaEhDespesaETipoEhReceita()
    {
        // Categoria de Despesa não pode ser usada em transação de Receita
        var (categoriaId, pessoaId) = await CriarPreRequisitos(
            Categoria.EFinalidade.Despesa,
            adultoBorn: new DateTime(1990, 1, 1));

        var dto = new CreateTransacaoDto
        {
            Descricao = "Tentativa inválida",
            Valor = 100m,
            Tipo = Transacao.ETipo.Receita,   // ← incompatível com categoria Despesa
            CategoriaId = categoriaId,
            PessoaId = pessoaId,
            Data = DateTime.Today
        };

        var response = await Client.PostAsJsonAsync(BaseUrl, dto);

        // A exceção é lançada na entidade e capturada pelo ExceptionMiddleware como 500
        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task Create_DeveRetornar500_QuandoCategoriaEhReceitaETipoEhDespesa()
    {
        // Categoria de Receita não pode ser usada em transação de Despesa
        var (categoriaId, pessoaId) = await CriarPreRequisitos(
            Categoria.EFinalidade.Receita,
            adultoBorn: new DateTime(1990, 1, 1));

        var dto = new CreateTransacaoDto
        {
            Descricao = "Tentativa inválida",
            Valor = 100m,
            Tipo = Transacao.ETipo.Despesa,   // ← incompatível com categoria Receita
            CategoriaId = categoriaId,
            PessoaId = pessoaId,
            Data = DateTime.Today
        };

        var response = await Client.PostAsJsonAsync(BaseUrl, dto);

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task Create_DeveRetornar201_QuandoCategoriaEhAmbasETipoEhDespesa()
    {
        // Categoria Ambas aceita qualquer tipo
        var (categoriaId, pessoaId) = await CriarPreRequisitos(
            Categoria.EFinalidade.Ambas,
            adultoBorn: new DateTime(1990, 1, 1));

        var dto = new CreateTransacaoDto
        {
            Descricao = "Investimento",
            Valor = 500m,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = categoriaId,
            PessoaId = pessoaId,
            Data = DateTime.Today
        };

        var response = await Client.PostAsJsonAsync(BaseUrl, dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    // -------------------------------------------------------------------------
    // REGRA DE NEGÓCIO 2: Menor de idade não pode registrar receita
    // -------------------------------------------------------------------------

    [Fact]
    public async Task Create_DeveRetornar500_QuandoMenorDeIdadeTentaRegistrarReceita()
    {
        // Pessoa com 15 anos não pode ter receita
        var (categoriaId, pessoaId) = await CriarPreRequisitos(
            Categoria.EFinalidade.Receita,
            adultoBorn: DateTime.Today.AddYears(-15));  // ← menor de idade

        var dto = new CreateTransacaoDto
        {
            Descricao = "Mesada",
            Valor = 50m,
            Tipo = Transacao.ETipo.Receita,
            CategoriaId = categoriaId,
            PessoaId = pessoaId,
            Data = DateTime.Today
        };

        var response = await Client.PostAsJsonAsync(BaseUrl, dto);

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task Create_DeveRetornar201_QuandoMenorDeIdadeRegistraDespesa()
    {
        // Menor de idade PODE registrar despesa
        var (categoriaId, pessoaId) = await CriarPreRequisitos(
            Categoria.EFinalidade.Despesa,
            adultoBorn: DateTime.Today.AddYears(-15));  // ← menor de idade

        var dto = new CreateTransacaoDto
        {
            Descricao = "Lanche",
            Valor = 10m,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = categoriaId,
            PessoaId = pessoaId,
            Data = DateTime.Today
        };

        var response = await Client.PostAsJsonAsync(BaseUrl, dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    // -------------------------------------------------------------------------
    // Categoria/Pessoa inexistente
    // -------------------------------------------------------------------------

    [Fact]
    public async Task Create_DeveRetornar400_QuandoCategoriaInexistente()
    {
        var pessoa = await CriarPessoa("Adulto", new DateTime(1990, 1, 1));

        var dto = new CreateTransacaoDto
        {
            Descricao = "Teste",
            Valor = 100m,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = Guid.NewGuid(),   // ← não existe
            PessoaId = pessoa.Id,
            Data = DateTime.Today
        };

        var response = await Client.PostAsJsonAsync(BaseUrl, dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_DeveRetornar400_QuandoPessoaInexistente()
    {
        var categoria = await CriarCategoria("Alimentação", Categoria.EFinalidade.Despesa);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Teste",
            Valor = 100m,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = categoria.Id,
            PessoaId = Guid.NewGuid(),   // ← não existe
            Data = DateTime.Today
        };

        var response = await Client.PostAsJsonAsync(BaseUrl, dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    // -------------------------------------------------------------------------
    // GET por ID
    // -------------------------------------------------------------------------

    [Fact]
    public async Task GetById_DeveRetornar404_QuandoTransacaoNaoExiste()
    {
        var response = await Client.GetAsync($"{BaseUrl}/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // -------------------------------------------------------------------------
    // Helpers
    // -------------------------------------------------------------------------

    private async Task<(Guid categoriaId, Guid pessoaId)> CriarPreRequisitos(
        Categoria.EFinalidade finalidade,
        DateTime adultoBorn)
    {
        var categoria = await CriarCategoria("Categoria Teste", finalidade);
        var pessoa = await CriarPessoa("Pessoa Teste", adultoBorn);
        return (categoria.Id, pessoa.Id);
    }

    private async Task<CategoriaDto> CriarCategoria(string descricao, Categoria.EFinalidade finalidade)
    {
        var dto = new CreateCategoriaDto { Descricao = descricao, Finalidade = finalidade };
        var response = await Client.PostAsJsonAsync("/api/v1/categorias", dto);
        return (await response.Content.ReadFromJsonAsync<CategoriaDto>())!;
    }

    private async Task<PessoaDto> CriarPessoa(string nome, DateTime dataNascimento)
    {
        var dto = new CreatePessoaDto { Nome = nome, DataNascimento = dataNascimento };
        var response = await Client.PostAsJsonAsync("/api/v1/pessoas", dto);
        return (await response.Content.ReadFromJsonAsync<PessoaDto>())!;
    }
}
