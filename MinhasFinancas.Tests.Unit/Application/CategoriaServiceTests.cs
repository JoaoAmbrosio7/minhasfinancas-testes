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
/// Testes unitários para CategoriaService.
/// </summary>
public class CategoriaServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<ICategoriaRepository> _categoriaRepoMock;
    private readonly CategoriaService _service;

    public CategoriaServiceTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _categoriaRepoMock = new Mock<ICategoriaRepository>();

        _uowMock.Setup(u => u.Categorias).Returns(_categoriaRepoMock.Object);
        _uowMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        _service = new CategoriaService(_uowMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_DeveRetornarNull_QuandoCategoriaNaoExiste()
    {
        _categoriaRepoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Categoria?)null);

        var resultado = await _service.GetByIdAsync(Guid.NewGuid());

        resultado.Should().BeNull();
    }

    [Fact]
    public async Task GetByIdAsync_DeveRetornarCategoriaDto_QuandoCategoriaExiste()
    {
        var categoria = new Categoria
        {
            Descricao = "Transporte",
            Finalidade = Categoria.EFinalidade.Despesa
        };

        _categoriaRepoMock
            .Setup(r => r.GetByIdAsync(categoria.Id))
            .ReturnsAsync(categoria);

        var resultado = await _service.GetByIdAsync(categoria.Id);

        resultado.Should().NotBeNull();
        resultado!.Descricao.Should().Be("Transporte");
        resultado.Finalidade.Should().Be(Categoria.EFinalidade.Despesa);
    }

    [Fact]
    public async Task CreateAsync_DeveLancarArgumentNullException_QuandoDtoEhNulo()
    {
        var acao = async () => await _service.CreateAsync(null!);

        await acao.Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact]
    public async Task CreateAsync_DeveRetornarCategoriaDto_QuandoDadosValidos()
    {
        _categoriaRepoMock
            .Setup(r => r.AddAsync(It.IsAny<Categoria>()))
            .Returns(Task.CompletedTask);

        var dto = new CreateCategoriaDto
        {
            Descricao = "Freelance",
            Finalidade = Categoria.EFinalidade.Receita
        };

        var resultado = await _service.CreateAsync(dto);

        resultado.Should().NotBeNull();
        resultado.Descricao.Should().Be("Freelance");
        resultado.Finalidade.Should().Be(Categoria.EFinalidade.Receita);
        resultado.Id.Should().NotBeEmpty();
    }
}
