using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

using NewsSnap.Domain.Entities;
using NewsSnap.Domain.Enums;

namespace NewsSnap.IntegrationTests;

public class TrendingAndFeedHealthTests(
    SqlServerFixture fixture)
    : IClassFixture<SqlServerFixture>
{
    // TEST 1: Verify all database migrations

    [Fact]
    public async Task Database_AllMigrationsApplied()
    {
        await using var db = fixture.CreateDbContext();

        var pendingMigrations =
            await db.Database.GetPendingMigrationsAsync();

        Assert.Empty(pendingMigrations);

        var appliedMigrations =
            await db.Database.GetAppliedMigrationsAsync();

        Assert.Contains(
            appliedMigrations,
            migration => migration.EndsWith(
                "_AddTrendingAndFeedHealth"));
    }

    // TEST 2: Compare Trending Stories View with LINQ

    [Fact]
    public async Task TrendingStories_MatchesLinq()
    {
        await using var db = fixture.CreateDbContext();

        await using var transaction =
            await db.Database.BeginTransactionAsync();

        var now = DateTimeOffset.UtcNow;

        var source1 = Source.Create(
            "BBC",
            "https://example.test/bbc");

        var source2 = Source.Create(
            "NDTV",
            "https://example.test/ndtv");

        var article1 = Article.Create(
            source1,
            "Cricket News",
            "https://example.test/article1",
            now.AddHours(-1));

        var article2 = Article.Create(
            source1,
            "Cricket News Update",
            "https://example.test/article2",
            now.AddHours(-2));

        var article3 = Article.Create(
            source2,
            "Latest Cricket News",
            "https://example.test/article3",
            now.AddHours(-3));

        var story = Story.Create(article1);

        story.AddArticle(article2);
        story.AddArticle(article3);
        story.MarkAsReady();

        var reader1 = Reader.Create(
            "reader1@example.test",
            "Reader One");

        var reader2 = Reader.Create(
            "reader2@example.test",
            "Reader Two");

        var reader3 = Reader.Create(
            "reader3@example.test",
            "Reader Three");

        var read1 = Interaction.Create(
            reader1, story, InteractionType.Read);

        var read2 = Interaction.Create(
            reader2, story, InteractionType.Read);

        var oldRead = Interaction.Create(
            reader3, story, InteractionType.Read);

        var like = Interaction.Create(
            reader1, story, InteractionType.Like);

        db.Sources.AddRange(source1, source2);
        db.Stories.Add(story);
        db.Readers.AddRange(reader1, reader2, reader3);

        db.Interactions.AddRange(
            read1, read2, oldRead, like);

        db.Entry(oldRead)
            .Property(x => x.CreatedAt)
            .CurrentValue = now.AddHours(-8);

        await db.SaveChangesAsync();

        // Calculate expected results using LINQ.

        var expectedSourceCount = await db.Articles
            .Where(a =>
                EF.Property<Guid?>(a, "StoryId") == story.Id)
            .Select(a => EF.Property<Guid>(a, "SourceId"))
            .Distinct()
            .CountAsync();

        var cutoff = now.AddHours(-6);
        var upperBound = DateTimeOffset.UtcNow;

        var expectedReads = await db.Interactions
            .Where(i =>
                i.StoryId == story.Id &&
                i.Type == InteractionType.Read &&
                i.CreatedAt >= cutoff &&
                i.CreatedAt <= upperBound)
            .CountAsync();

        // Read actual results from the SQL view.

        var actual = await db.Database
            .SqlQuery<TrendingStoryResult>($"""
                SELECT StoryId,
                       SourceCount,
                       ReadsLast6Hours
                FROM dbo.vw_TrendingStories
                WHERE StoryId = {story.Id}
                """)
            .SingleAsync();

        // Compare LINQ and SQL results.

        Assert.Equal(2, expectedSourceCount);
        Assert.Equal(2, expectedReads);

        Assert.Equal(story.Id, actual.StoryId);
        Assert.Equal(expectedSourceCount, actual.SourceCount);
        Assert.Equal(expectedReads, actual.ReadsLast6Hours);

        await transaction.RollbackAsync();
    }

    // TEST 3: Compare Feed Health View with LINQ

    [Fact]
    public async Task FeedHealth_MatchesLinq()
    {
        await using var db = fixture.CreateDbContext();

        await using var transaction =
            await db.Database.BeginTransactionAsync();

        var now = DateTimeOffset.UtcNow;

        var source = Source.Create(
            "Feed Health Test",
            "https://example.test/health-feed");

        source.RecordSuccess();

        for (int i = 0; i < 5; i++)
        {
            source.RecordFailure();
        }

        var article1 = Article.Create(
            source,
            "Recent News One",
            "https://example.test/health-article1",
            now.AddHours(-2));

        var article2 = Article.Create(
            source,
            "Recent News Two",
            "https://example.test/health-article2",
            now.AddHours(-10));

        var oldArticle = Article.Create(
            source,
            "Old News",
            "https://example.test/health-article3",
            now.AddHours(-30));

        db.Sources.Add(source);

        db.Articles.AddRange(
            article1,
            article2,
            oldArticle);

        await db.SaveChangesAsync();

        // Calculate expected results using LINQ.

        var cutoff = now.AddHours(-24);
        var upperBound = DateTimeOffset.UtcNow;

        var expectedItems = await db.Articles
            .Where(a =>
                EF.Property<Guid>(a, "SourceId") == source.Id &&
                a.PublishedAt >= cutoff &&
                a.PublishedAt <= upperBound)
            .CountAsync();

        var expectedSource = await db.Sources
            .AsNoTracking()
            .SingleAsync(s => s.Id == source.Id);

        // Read actual results from the SQL view.

        var actual = await db.Database
            .SqlQuery<FeedHealthResult>($"""
                SELECT SourceId,
                       Health,
                       LastSuccessAt,
                       ConsecutiveFailures,
                       ItemsPerDay
                FROM dbo.vw_FeedHealth
                WHERE SourceId = {source.Id}
                """)
            .SingleAsync();

        // Compare LINQ and SQL results.

        Assert.Equal(2, expectedItems);
        Assert.Equal(5, expectedSource.ConsecutiveFailures);
        Assert.Equal(SourceHealth.Degraded, expectedSource.Health);
        Assert.NotNull(expectedSource.LastSuccessAt);

        Assert.Equal(expectedSource.Id, actual.SourceId);

        Assert.Equal(
            expectedSource.Health.ToString(),
            actual.Health);

        Assert.Equal(
            expectedSource.LastSuccessAt,
            actual.LastSuccessAt);

        Assert.Equal(
            expectedSource.ConsecutiveFailures,
            actual.ConsecutiveFailures);

        Assert.Equal(expectedItems, actual.ItemsPerDay);

        await transaction.RollbackAsync();
    }

    // TEST 4: Compare Reader Top Categories with LINQ

    [Fact]
    public async Task ReaderTopCategories_MatchesLinq()
    {
        await using var db = fixture.CreateDbContext();

        await using var transaction =
            await db.Database.BeginTransactionAsync();

        var source = Source.Create(
            "Category Test Source",
            "https://example.test/category-feed");

        var reader = Reader.Create(
            "category-reader@example.test",
            "Category Reader");

        var otherReader = Reader.Create(
            "other-reader@example.test",
            "Other Reader");

        var categories = new[]
        {
            Category.Create("Sports"),
            Category.Create("Technology"),
            Category.Create("Business"),
            Category.Create("Politics")
        };

        db.Sources.Add(source);
        db.Readers.AddRange(reader, otherReader);
        db.Categories.AddRange(categories);

        var now = DateTimeOffset.UtcNow;

        for (int i = 0; i < categories.Length; i++)
        {
            var article = Article.Create(
                source,
                $"Category News {i}",
                $"https://example.test/category-article-{i}",
                now.AddHours(-1));

            var story = Story.Create(article);

            story.AssignCategory(categories[i].Id);
            story.MarkAsReady();

            db.Stories.Add(story);

            var types = new[]
            {
                InteractionType.Read,
                InteractionType.Like,
                InteractionType.Save,
                InteractionType.Share
            };

            for (int j = 0; j < 4 - i; j++)
            {
                db.Interactions.Add(
                    Interaction.Create(
                        reader,
                        story,
                        types[j]));
            }

            db.Interactions.Add(
                Interaction.Create(
                    otherReader,
                    story,
                    InteractionType.Read));
        }

        await db.SaveChangesAsync();

        // Calculate expected results using LINQ.

        var expected = await (
            from interaction in db.Interactions
            join story in db.Stories
                on interaction.StoryId equals story.Id
            join category in db.Categories
                on story.CategoryId equals (Guid?)category.Id
            where interaction.ReaderId == reader.Id
            group interaction by new
            {
                category.Id,
                category.Name
            }
            into categoryGroup
            orderby categoryGroup.Count() descending,
                    categoryGroup.Key.Name,
                    categoryGroup.Key.Id
            select new ReaderCategoryResult
            {
                CategoryId = categoryGroup.Key.Id,
                CategoryName = categoryGroup.Key.Name,
                InteractionCount = categoryGroup.Count()
            })
            .Take(3)
            .ToListAsync();

        // Execute the SQL stored procedure.

        var actual = await db.Database
            .SqlQuery<ReaderCategoryResult>($"""
                EXEC dbo.sp_ReaderTopCategories
                    @ReaderId = {reader.Id}
                """)
            .ToListAsync();

        // Compare LINQ and SQL results.

        Assert.Equal(3, actual.Count);

        Assert.Equal(
            new[] { "Sports", "Technology", "Business" },
            actual.Select(x => x.CategoryName).ToArray());

        Assert.Equal(
            new[] { 4, 3, 2 },
            actual.Select(x => x.InteractionCount).ToArray());

        Assert.Equal(
            expected.Select(x =>
                (x.CategoryId, x.CategoryName, x.InteractionCount)),
            actual.Select(x =>
                (x.CategoryId, x.CategoryName, x.InteractionCount)));

        await transaction.RollbackAsync();
    }
    [Fact]
    public async Task Migration_CanRollbackAndReapply()
    {
        await using var db = fixture.CreateDbContext();

        var migrator = db.GetService<IMigrator>();

        try
        {
            // Roll back Issue 7 migration.

            await migrator.MigrateAsync(
                "20261226171834_AddStoryCategory");

            // Verify that SQL objects have been removed.

            var removedObjects = await db.Database
                .SqlQueryRaw<int>("""
                SELECT COUNT(*) AS Value
                FROM sys.objects
                WHERE schema_id = SCHEMA_ID('dbo')
                  AND name IN
                  (
                      'vw_TrendingStories',
                      'vw_FeedHealth',
                      'sp_ReaderTopCategories'
                  )
                """)
                .SingleAsync();

            Assert.Equal(0, removedObjects);

            // Verify that new columns have been removed.

            var remainingColumns = await db.Database
                .SqlQueryRaw<int>("""
                SELECT COUNT(*) AS Value
                FROM sys.columns
                WHERE object_id = OBJECT_ID('dbo.Sources')
                  AND name IN
                  (
                      'LastSuccessAt',
                      'ConsecutiveFailures'
                  )
                """)
                .SingleAsync();

            Assert.Equal(0, remainingColumns);

            // Verify that new indexes have been removed.

            var remainingIndexes = await db.Database
                .SqlQueryRaw<int>("""
                SELECT COUNT(*) AS Value
                FROM sys.indexes
                WHERE
                    (
                        object_id = OBJECT_ID('dbo.Articles')
                        AND name IN
                        (
                            'IX_Articles_SourceId_PublishedAt',
                            'IX_Articles_StoryId_SourceId'
                        )
                    )
                    OR
                    (
                        object_id = OBJECT_ID('dbo.Interactions')
                        AND name =
                            'IX_Interactions_Kind_CreatedAt_StoryId'
                    )
                """)
                .SingleAsync();

            Assert.Equal(0, remainingIndexes);

            // Verify that original indexes are restored.

            var restoredIndexes = await db.Database
                .SqlQueryRaw<int>("""
                SELECT COUNT(*) AS Value
                FROM sys.indexes
                WHERE object_id = OBJECT_ID('dbo.Articles')
                  AND name IN
                  (
                      'IX_Articles_SourceId',
                      'IX_Articles_StoryId'
                  )
                """)
                .SingleAsync();

            Assert.Equal(2, restoredIndexes);
        }
        finally
        {
            // Always restore the latest database schema.

            await migrator.MigrateAsync();
        }

        // Verify that all migrations are applied again.

        var pendingMigrations =
            await db.Database.GetPendingMigrationsAsync();

        Assert.Empty(pendingMigrations);

        // Verify that SQL objects have been recreated.

        var recreatedObjects = await db.Database
            .SqlQueryRaw<int>("""
            SELECT COUNT(*) AS Value
            FROM sys.objects
            WHERE schema_id = SCHEMA_ID('dbo')
              AND name IN
              (
                  'vw_TrendingStories',
                  'vw_FeedHealth',
                  'sp_ReaderTopCategories'
              )
            """)
            .SingleAsync();

        Assert.Equal(3, recreatedObjects);
    }

    // RESULT CLASS 1: Trending Stories

    public sealed class TrendingStoryResult
    {
        public Guid StoryId { get; set; }

        public int SourceCount { get; set; }

        public int ReadsLast6Hours { get; set; }
    }

    // RESULT CLASS 2: Feed Health

    public sealed class FeedHealthResult
    {
        public Guid SourceId { get; set; }

        public string Health { get; set; } = string.Empty;

        public DateTimeOffset? LastSuccessAt { get; set; }

        public int ConsecutiveFailures { get; set; }

        public int ItemsPerDay { get; set; }
    }

    // RESULT CLASS 3: Reader Top Categories

    public sealed class ReaderCategoryResult
    {
        public Guid CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public int InteractionCount { get; set; }
    }
}