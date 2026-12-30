using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using NewsSnap.Domain.Entities;
using NewsSnap.Infrastructure.Persistence;

using Testcontainers.MsSql;

using Xunit;

namespace NewsSnap.IntegrationTests;

public sealed class RetentionTests
{
    [Fact]
    public async Task ClearsOldExtracts_AndKeepsArticlesAndStories()
    {
        await using var sql = new MsSqlBuilder("newssnap-sqlserver:latest").Build();
        await sql.StartAsync();

        // Full-text search can't be created in the master database
        var connection = new SqlConnectionStringBuilder(sql.GetConnectionString())
        {
            InitialCatalog = "RetentionTests"
        };
        var options = new DbContextOptionsBuilder<NewsSnapDbContext>()
            .UseSqlServer(connection.ConnectionString)
            .Options;

        await using var db = new NewsSnapDbContext(options);
        await db.Database.MigrateAsync();

        var source = Source.Create("Test", "https://example.com/feed");
        var old = DateTimeOffset.UtcNow.AddDays(-60);
        var articles = Enumerable.Range(1, 2500)
            .Select(i => Article.Create(source, $"Old {i}", $"https://example.com/{i}", old, "text"))
            .ToList();

        db.Articles.AddRange(articles);
        db.Articles.Add(Article.Create(
            source, "New", "https://example.com/new", DateTimeOffset.UtcNow, "text"));
        db.Stories.Add(Story.Create(articles[0]));
        await db.SaveChangesAsync();

        var cleared = await new RetentionService(db).ClearOldExtractsAsync(30);

        Assert.Equal(2500, cleared);
        Assert.Equal(2501, await db.Articles.CountAsync());
        Assert.Equal(1, await db.Articles.CountAsync(a => a.Extract != ""));
        Assert.Equal(1, await db.Stories.CountAsync());
    }
}