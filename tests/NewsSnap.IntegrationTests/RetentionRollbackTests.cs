using System.Data.Common;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

using NewsSnap.Domain.Entities;
using NewsSnap.Infrastructure.Persistence;

using Testcontainers.MsSql;

using Xunit;

namespace NewsSnap.IntegrationTests;

public sealed class RetentionRollbackTests
{
    [Fact]
    public async Task FailedBatch_IsRolledBack_AndEarlierBatchStays()
    {
        await using var sql = new MsSqlBuilder("newssnap-sqlserver:latest").Build();
        await sql.StartAsync();

        var connection = new SqlConnectionStringBuilder(sql.GetConnectionString())
        {
            InitialCatalog = "RollbackTests"
        }.ConnectionString;

        await using var db = new NewsSnapDbContext(
            new DbContextOptionsBuilder<NewsSnapDbContext>().UseSqlServer(connection).Options);
        await db.Database.MigrateAsync();

        var source = Source.Create("Test", "https://example.com/feed");
        var old = DateTimeOffset.UtcNow.AddDays(-60);
        db.Articles.AddRange(Enumerable.Range(1, 1500)
            .Select(i => Article.Create(source, $"Old {i}", $"https://example.com/{i}", old, "text")));
        await db.SaveChangesAsync();

        await using var failingDb = new NewsSnapDbContext(
            new DbContextOptionsBuilder<NewsSnapDbContext>()
                .UseSqlServer(connection)
                .AddInterceptors(new FailSecondCommit())
                .Options);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => new RetentionService(failingDb).ClearOldExtractsAsync(30));

        Assert.Equal(500, await db.Articles.CountAsync(a => a.Extract != ""));
    }

    private sealed class FailSecondCommit : DbTransactionInterceptor
    {
        private int _commits;

        public override ValueTask<InterceptionResult> TransactionCommittingAsync(
            DbTransaction transaction,
            TransactionEventData eventData,
            InterceptionResult result,
            CancellationToken cancellationToken = default)
        {
            if (++_commits == 2)
            {
                throw new InvalidOperationException("Forced failure");
            }

            return ValueTask.FromResult(result);
        }
    }
}