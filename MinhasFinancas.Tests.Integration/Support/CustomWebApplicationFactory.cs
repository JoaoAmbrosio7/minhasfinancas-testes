using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MinhasFinancas.API.Controllers;
using MinhasFinancas.Infrastructure.Data;

namespace MinhasFinancas.Tests.Integration.Support;

/// <summary>
/// Factory customizada que sobe a API em memória substituindo o banco de dados.
/// Usa SQLite com arquivo temporário para garantir compatibilidade total com as
/// queries da aplicação (subqueries, Sum, etc.), ao contrário do InMemory provider
/// que não suporta todas as operações SQL.
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<CategoriasController>
{
    private readonly string _dbPath;

    public CustomWebApplicationFactory()
    {
        // Arquivo temporário único por instância — isolamento entre testes
        _dbPath = Path.Combine(Path.GetTempPath(), $"mf_test_{Guid.NewGuid()}.db");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Remove o DbContext registrado pela aplicação
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<MinhasFinancasDbContext>));

            if (descriptor != null)
                services.Remove(descriptor);

            // SQLite com arquivo temporário — compatível com todas as queries da aplicação
            services.AddDbContext<MinhasFinancasDbContext>(options =>
                options.UseSqlite($"Data Source={_dbPath}"));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        // Limpa o arquivo de banco temporário após cada teste
        if (disposing && File.Exists(_dbPath))
        {
            try { File.Delete(_dbPath); } catch { /* ignora erros de limpeza */ }
        }
    }
}
