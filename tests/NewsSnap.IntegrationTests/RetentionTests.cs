using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;

using NewsSnap.Application.Retention;
using NewsSnap.Domain.Entities;
using NewsSnap.Infrastructure.Persistence;
using Testcontainers.MsSql;

namespace NewsSnap.IntegrationTests;

public sealed class RetentionTests : IAsyncLifetime
{
    private readonly MsSqlContainer _container =
        new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").WithDatabase("NewsSnapTests").Build();

    private WebApplicationFactory<Program> _factory = null!;

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
                builder.UseSetting("ConnectionStrings:Default", _container.GetConnectionString()));

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<NewsSnapDbContext>();
        var migrator = db.GetService<IMigrator>();
        var script = System.Text.RegularExpressions.Regex.Replace(
            migrator.GenerateScript(),
            @"CREATE FULLTEXT[^;]*;",
            "",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase
                | System.Text.RegularExpressions.RegexOptions.Singleline);
        var chunks = System.Text.RegularExpressions.Regex.Split(script, @"(?m)^GO\s*$");
        foreach (var chunk in chunks.Where(c => !string.IsNullOrWhiteSpace(c)))
            await db.Database.ExecuteSqlRawAsync(chunk);
    }

    public async Task DisposeAsync()
    {
        await _factory.DisposeAsync();
        await _container.DisposeAsync();
    }

    [Fact]
    public async Task Run_ClearsOldExtractsInBatches_AndKeepsRowsAndLinks()
    {
        var marker = Guid.NewGuid().ToString("N");
        var source = Source.Create($"retention-{marker}", $"https://example.com/{marker}/feed");
        var now = DateTimeOffset.UtcNow;

        try
        {
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<NewsSnapDbContext>();
                db.Sources.Add(source);

                var articles = Enumerable.Range(0, 2500).Select(i => Article.Create(
                    source, $"old-{marker}-{i}", $"https://example.com/{marker}/old/{i}",
                    now.AddDays(-60), "old extract")).ToList();

                articles.AddRange(Enumerable.Range(0, 5).Select(i => Article.Create(
                    source, $"new-{marker}-{i}", $"https://example.com/{marker}/new/{i}",
                    now.AddDays(-1), "new extract")));

                db.Articles.AddRange(articles);
                await db.SaveChangesAsync();
            }

            RunRetentionResult result;
            using (var scope = _factory.Services.CreateScope())
            {
                var retention = scope.ServiceProvider.GetRequiredService<IRetentionService>();
                result = await retention.RunAsync(new RunRetentionRequest(30, 1000));
            }

            Assert.True(result.ExtractsCleared >= 2500);
            Assert.True(result.Batches >= 3);

            using var check = _factory.Services.CreateScope();
            var db2 = check.ServiceProvider.GetRequiredService<NewsSnapDbContext>();
            var mine = db2.Articles.AsNoTracking().Where(a => a.Source.Id == source.Id);

            Assert.Equal(2505, await mine.CountAsync());
            Assert.Equal(2500, await mine.CountAsync(a => a.Extract == ""));
            Assert.Equal(5, await mine.CountAsync(a => a.Extract == "new extract"));
            Assert.Equal(0, await mine.CountAsync(a => a.Link == ""));
        }
        finally
        {
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<NewsSnapDbContext>();
            await db.Articles.Where(a => a.Source.Id == source.Id).ExecuteDeleteAsync();
            await db.Sources.Where(s => s.Id == source.Id).ExecuteDeleteAsync();
        }
    }
}