using FluentAssertions;
using MinhasFinancas.Application.DTOs;
using MinhasFinancas.Application.Services;
using MinhasFinancas.Domain.Entities;
using MinhasFinancas.Domain.Interfaces;
using MinhasFinancas.Domain.ValueObjects;
using Moq;
using Xunit;

namespace MinhasFinancas.Tests.Unit.Application;

/// <summary>
/// Testes unitários para TransacaoService.
/// Foco: comportamento do serviço ao criar transações com dados inválidos.
/// </summary>
public class TransacaoServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<ICategoriaRepository> _categoriaRepoMock;
    private readonly Mock<IPessoaRepository> _pessoaRepoMock;
    private readonly Mock<ITransacaoRepository> _transacaoRepoMock;
    private readonly TransacaoService _service;

    public TransacaoServiceTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _categoriaRepoMock = new Mock<ICategoriaRepository>();
        _pessoaRepoMock = new Mock<IPessoaRepository>();
        _transacaoRepoMock = new Mock<ITransacaoRepository>();

        _uowMock.Setup(u => u.Categorias).Returns(_categoriaRepoMock.Object);
        _uowMock.Setup(u => u.Pessoas).Returns(_pessoaRepoMock.Object);
        _uowMock.Setup(u => u.Transacoes).Returns(_transacaoRepoMock.Object);
        _uowMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        _service = new TransacaoService(_uowMock.Object);
    }

    // -------------------------------------------------------------------------
    // Categoria não encontrada
    // -------------------------------------------------------------------------

    [Fact]
    public async Task CreateAsync_DeveLancarArgumentException_QuandoCategoriaInexistente()
    {
        _categoriaRepoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Categoria?)null);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Teste",
            Valor = 100m,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = Guid.NewGuid(),
            PessoaId = Guid.NewGuid(),
            Data = DateTime.Today
        };

        var acao = async () => await _service.CreateAsync(dto);

        await acao.Should().ThrowAsync<ArgumentException>()
            .WithMessage("*Categoria não encontrada*");
    }

    // -------------------------------------------------------------------------
    // Pessoa não encontrada
    // -------------------------------------------------------------------------

    [Fact]
    public async Task CreateAsync_DeveLancarArgumentException_QuandoPessoaInexistente()
    {
        var categoria = new Categoria
        {
            Descricao = "Alimentação",
            Finalidade = Categoria.EFinalidade.Despesa
        };

        _categoriaRepoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(categoria);

        _pessoaRepoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Pessoa?)null);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Teste",
            Valor = 100m,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = categoria.Id,
            PessoaId = Guid.NewGuid(),
            Data = DateTime.Today
        };

        var acao = async () => await _service.CreateAsync(dto);

        await acao.Should().ThrowAsync<ArgumentException>()
            .WithMessage("*Pessoa não encontrada*");
    }

    // -------------------------------------------------------------------------
    // Criação bem-sucedida
    // -------------------------------------------------------------------------

    [Fact]
    public async Task CreateAsync_DeveRetornarTransacaoDto_QuandoDadosValidos()
    {
        var categoria = new Categoria
        {
            Descricao = "Alimentação",
            Finalidade = Categoria.EFinalidade.Despesa
        };

        var pessoa = new Pessoa
        {
            Nome = "João",
            DataNascimento = DateTime.Today.AddYears(-30)
        };

        _categoriaRepoMock
            .Setup(r => r.GetByIdAsync(categoria.Id))
            .ReturnsAsync(categoria);

        _pessoaRepoMock
            .Setup(r => r.GetByIdAsync(pessoa.Id))
            .ReturnsAsync(pessoa);

        _transacaoRepoMock
            .Setup(r => r.AddAsync(It.IsAny<Transacao>()))
            .Returns(Task.CompletedTask);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Compra no mercado",
            Valor = 150m,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = categoria.Id,
            PessoaId = pessoa.Id,
            Data = DateTime.Today
        };

        var resultado = await _service.CreateAsync(dto);

        resultado.Should().NotBeNull();
        resultado.Descricao.Should().Be("Compra no mercado");
        resultado.Valor.Should().Be(150m);
        resultado.Tipo.Should().Be(Transacao.ETipo.Despesa);
    }
}
