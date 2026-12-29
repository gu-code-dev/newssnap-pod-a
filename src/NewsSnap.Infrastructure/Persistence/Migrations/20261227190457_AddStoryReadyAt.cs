using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NewsSnap.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddStoryReadyAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ReadyAt",
                table: "Stories",
                type: "datetimeoffset",
                nullable: true);

            // Stories that are already ready take the time of their newest article.
            migrationBuilder.Sql(
                "UPDATE s SET ReadyAt = COALESCE(" +
                "(SELECT MAX(a.PublishedAt) FROM Articles a WHERE a.StoryId = s.Id), SYSDATETIMEOFFSET()) " +
                "FROM Stories s WHERE s.Status = 'Ready';");

            migrationBuilder.CreateIndex(
                name: "IX_Stories_Status_ReadyAt_Id",
                table: "Stories",
                columns: new[] { "Status", "ReadyAt", "Id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Stories_Status_ReadyAt_Id",
                table: "Stories");

            migrationBuilder.DropColumn(
                name: "ReadyAt",
                table: "Stories");
        }
    }
}