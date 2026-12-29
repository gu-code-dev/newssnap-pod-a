using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NewsSnap.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTrendingAndFeedHealth : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Articles_SourceId",
                table: "Articles");

            migrationBuilder.DropIndex(
                name: "IX_Articles_StoryId",
                table: "Articles");

            migrationBuilder.AddColumn<int>(
                name: "ConsecutiveFailures",
                table: "Sources",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LastSuccessAt",
                table: "Sources",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Interactions_Kind_CreatedAt_StoryId",
                table: "Interactions",
                columns: new[] { "Kind", "CreatedAt", "StoryId" });

            migrationBuilder.CreateIndex(
                name: "IX_Articles_SourceId_PublishedAt",
                table: "Articles",
                columns: new[] { "SourceId", "PublishedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Articles_StoryId_SourceId",
                table: "Articles",
                columns: new[] { "StoryId", "SourceId" });

            // 1. Trending Stories View

            migrationBuilder.Sql(@"
                EXEC(N'
                    CREATE VIEW dbo.vw_TrendingStories AS
                    SELECT
                        s.Id AS StoryId,
                        s.Headline,
                        s.CategoryId,
                        s.Status,
                        COALESCE(a.SourceCount, 0) AS SourceCount,
                        COALESCE(i.ReadsLast6Hours, 0) AS ReadsLast6Hours
                    FROM dbo.Stories s
                    LEFT JOIN
                    (
                        SELECT
                            StoryId,
                            COUNT(DISTINCT SourceId) AS SourceCount
                        FROM dbo.Articles
                        GROUP BY StoryId
                    ) a ON s.Id = a.StoryId
                    LEFT JOIN
                    (
                        SELECT
                            StoryId,
                            COUNT(*) AS ReadsLast6Hours
                        FROM dbo.Interactions
                        WHERE Kind = ''Read''
                          AND CreatedAt >= DATEADD(HOUR, -6, SYSDATETIMEOFFSET())
                          AND CreatedAt <= SYSDATETIMEOFFSET()
                        GROUP BY StoryId
                    ) i ON s.Id = i.StoryId;
                ');
            ");

            // 2. Feed Health View

            migrationBuilder.Sql(@"
                EXEC(N'
                    CREATE VIEW dbo.vw_FeedHealth AS
                    SELECT
                        s.Id AS SourceId,
                        s.Name,
                        s.FeedUrl,
                        s.Health,
                        s.LastSuccessAt,
                        s.ConsecutiveFailures,
                        COALESCE(a.ItemsPerDay, 0) AS ItemsPerDay
                    FROM dbo.Sources s
                    LEFT JOIN
                    (
                        SELECT
                            SourceId,
                            COUNT(*) AS ItemsPerDay
                        FROM dbo.Articles
                        WHERE PublishedAt >= DATEADD(DAY, -1, SYSDATETIMEOFFSET())
                          AND PublishedAt <= SYSDATETIMEOFFSET()
                        GROUP BY SourceId
                    ) a ON s.Id = a.SourceId;
                ');
            ");

            // 3. Reader Top Categories Stored Procedure

            migrationBuilder.Sql(@"
                EXEC(N'
                    CREATE PROCEDURE dbo.sp_ReaderTopCategories
                        @ReaderId UNIQUEIDENTIFIER
                    AS
                    BEGIN
                        SET NOCOUNT ON;

                        SELECT TOP (3)
                            c.Id AS CategoryId,
                            c.Name AS CategoryName,
                            COUNT(*) AS InteractionCount
                        FROM dbo.Interactions i
                        INNER JOIN dbo.Stories s
                            ON i.StoryId = s.Id
                        INNER JOIN dbo.Categories c
                            ON s.CategoryId = c.Id
                        WHERE i.ReaderId = @ReaderId
                        GROUP BY c.Id, c.Name
                        ORDER BY
                            InteractionCount DESC,
                            c.Name ASC,
                            c.Id ASC;
                    END;
                ');
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Remove stored procedure and views first

            migrationBuilder.Sql(
                "DROP PROCEDURE IF EXISTS dbo.sp_ReaderTopCategories;");

            migrationBuilder.Sql(
                "DROP VIEW IF EXISTS dbo.vw_FeedHealth;");

            migrationBuilder.Sql(
                "DROP VIEW IF EXISTS dbo.vw_TrendingStories;");

            // Remove new indexes

            migrationBuilder.DropIndex(
                name: "IX_Interactions_Kind_CreatedAt_StoryId",
                table: "Interactions");

            migrationBuilder.DropIndex(
                name: "IX_Articles_SourceId_PublishedAt",
                table: "Articles");

            migrationBuilder.DropIndex(
                name: "IX_Articles_StoryId_SourceId",
                table: "Articles");

            // Remove new columns

            migrationBuilder.DropColumn(
                name: "ConsecutiveFailures",
                table: "Sources");

            migrationBuilder.DropColumn(
                name: "LastSuccessAt",
                table: "Sources");

            // Restore original indexes

            migrationBuilder.CreateIndex(
                name: "IX_Articles_SourceId",
                table: "Articles",
                column: "SourceId");

            migrationBuilder.CreateIndex(
                name: "IX_Articles_StoryId",
                table: "Articles",
                column: "StoryId");
        }
    }
}