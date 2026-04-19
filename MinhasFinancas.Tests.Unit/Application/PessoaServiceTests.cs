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
/// Testes unitários para PessoaService.
/// Foco: comportamento do serviço nas operações de CRUD.
/// </summary>
public class PessoaServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<IPessoaRepository> _pessoaRepoMock;
    private readonly PessoaService _service;

    public PessoaServiceTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _pessoaRepoMock = new Mock<IPessoaRepository>();

        _uowMock.Setup(u => u.Pessoas).Returns(_pessoaRepoMock.Object);
        _uowMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        _service = new PessoaService(_uowMock.Object);
    }

    // -------------------------------------------------------------------------
    // GetByIdAsync
    // -------------------------------------------------------------------------

    [Fact]
    public async Task GetByIdAsync_DeveRetornarNull_QuandoPessoaNaoExiste()
    {
        _pessoaRepoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Pessoa?)null);

        var resultado = await _service.GetByIdAsync(Guid.NewGuid());

        resultado.Should().BeNull();
    }

    [Fact]
    public async Task GetByIdAsync_DeveRetornarPessoaDto_QuandoPessoaExiste()
    {
        var pessoa = new Pessoa
        {
            Nome = "Maria",
            DataNascimento = new DateTime(1990, 5, 10)
        };

        _pessoaRepoMock
            .Setup(r => r.GetByIdAsync(pessoa.Id))
            .ReturnsAsync(pessoa);

        var resultado = await _service.GetByIdAsync(pessoa.Id);

        resultado.Should().NotBeNull();
        resultado!.Nome.Should().Be("Maria");
        resultado.Id.Should().Be(pessoa.Id);
    }

    // -------------------------------------------------------------------------
    // CreateAsync
    // -------------------------------------------------------------------------

    [Fact]
    public async Task CreateAsync_DeveLancarArgumentNullException_QuandoDtoEhNulo()
    {
        var acao = async () => await _service.CreateAsync(null!);

        await acao.Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact]
    public async Task CreateAsync_DeveRetornarPessoaDto_QuandoDadosValidos()
    {
        _pessoaRepoMock
            .Setup(r => r.AddAsync(It.IsAny<Pessoa>()))
            .Returns(Task.CompletedTask);

        var dto = new CreatePessoaDto
        {
            Nome = "Carlos",
            DataNascimento = new DateTime(1985, 3, 20)
        };

        var resultado = await _service.CreateAsync(dto);

        resultado.Should().NotBeNull();
        resultado.Nome.Should().Be("Carlos");
        resultado.Id.Should().NotBeEmpty();
    }

    // -------------------------------------------------------------------------
    // UpdateAsync
    // -------------------------------------------------------------------------

    [Fact]
    public async Task UpdateAsync_DeveLancarKeyNotFoundException_QuandoPessoaNaoExiste()
    {
        _pessoaRepoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Pessoa?)null);

        var dto = new UpdatePessoaDto { Nome = "Novo Nome", DataNascimento = DateTime.Today.AddYears(-25) };

        var acao = async () => await _service.UpdateAsync(Guid.NewGuid(), dto);

        await acao.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("*Pessoa não encontrada*");
    }

    // -------------------------------------------------------------------------
    // DeleteAsync
    // -------------------------------------------------------------------------

    [Fact]
    public async Task DeleteAsync_DeveChamarDeleteNoRepositorio_QuandoIdValido()
    {
        var id = Guid.NewGuid();

        _pessoaRepoMock
            .Setup(r => r.DeleteAsync(id))
            .Returns(Task.CompletedTask);

        await _service.DeleteAsync(id);

        _pessoaRepoMock.Verify(r => r.DeleteAsync(id), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
}
