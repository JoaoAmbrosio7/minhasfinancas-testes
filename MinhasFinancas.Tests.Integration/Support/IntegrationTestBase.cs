using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using MinhasFinancas.Infrastructure.Data;

namespace MinhasFinancas.Tests.Integration.Support;

/// <summary>
/// Classe base para todos os testes de integração.
/// Fornece o HttpClient configurado e helpers para setup de dados.
/// </summary>
public abstract class IntegrationTestBase : IDisposable
{
    protected readonly CustomWebApplicationFactory Factory;
    protected readonly HttpClient Client;

    protected IntegrationTestBase()
    {
        Factory = new CustomWebApplicationFactory();
        Client = Factory.CreateClient();

        // Garante que o schema do banco está criado antes de cada teste
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MinhasFinancasDbContext>();
        db.Database.EnsureCreated();
    }

    /// <summary>
    /// Executa uma ação diretamente no DbContext para preparar dados de teste.
    /// </summary>
    protected async Task ExecuteDbContextAsync(Func<MinhasFinancasDbContext, Task> action)
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MinhasFinancasDbContext>();
        await action(db);
    }

    public void Dispose()
    {
        Client.Dispose();
        Factory.Dispose();
    }
}
