// tests/Hei.IntegrationTests/HeiWebApplicationFactory.cs
using Hei.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Hei.IntegrationTests;

/// <summary>Factory para tests de integración con base de datos InMemory.</summary>
public class HeiWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Reemplazar SQL Server con InMemory para tests
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<HeiDbContext>));
            if (descriptor != null)
                services.Remove(descriptor);

            services.AddDbContext<HeiDbContext>(options =>
                options.UseInMemoryDatabase("HeiTestDb_" + Guid.NewGuid().ToString("N")));
        });

        builder.UseEnvironment("Development");
    }
}
