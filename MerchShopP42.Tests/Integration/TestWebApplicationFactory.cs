using MerchShopP42.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MerchShopP42.Tests.Integration;

public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"merchshop-tests-{Guid.NewGuid():N}.db");
    private readonly string _inMemoryDbName = $"TestDb-{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptors = services
                .Where(d => d.ServiceType == typeof(DbContextOptions<MerchShopDb>)
                         || d.ServiceType == typeof(DbContextOptions)
                         || d.ServiceType == typeof(IDbContextOptionsConfiguration<MerchShopDb>)

                         )
                .ToList();
            foreach (var d in descriptors)
            {
                services.Remove(d);
            }

            //services.AddDbContext<MerchShopDb>(o => o.UseSqlite($"Data Source={_dbPath}"));
            // Use InMemory database for testing
            services.AddDbContext<MerchShopDb>(o => o.UseInMemoryDatabase(_inMemoryDbName));

        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);
        using var scope = host.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<MerchShopDb>().Database.EnsureCreated();
        return host;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        //Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        //try { File.Delete(_dbPath); } catch { }
        
        // InMemory database does not require cleanup
    }
}
