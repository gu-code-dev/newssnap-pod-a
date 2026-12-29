using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using NewsSnap.Infrastructure.Persistence;

using Testcontainers.MsSql;

namespace NewsSnap.IntegrationTests;

public sealed class SqlServerFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _container =
        new MsSqlBuilder("newssnap-sqlserver:latest")
            .WithPassword("NewsSnap_Test123!")
            .Build();

    public NewsSnapDbContext CreateDbContext()
    {
        var connectionStringBuilder =
            new SqlConnectionStringBuilder(
                _container.GetConnectionString())
            {
                InitialCatalog = "NewsSnapIntegrationTests"
            };

        var options =
            new DbContextOptionsBuilder<NewsSnapDbContext>()
                .UseSqlServer(connectionStringBuilder.ConnectionString)
                .Options;

        return new NewsSnapDbContext(options);
    }

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        await using var db = CreateDbContext();

        await db.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await _container.DisposeAsync();
    }
}