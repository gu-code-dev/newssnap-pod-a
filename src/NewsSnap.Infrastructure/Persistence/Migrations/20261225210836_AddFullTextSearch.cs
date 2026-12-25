using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NewsSnap.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFullTextSearch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "CREATE FULLTEXT CATALOG NewsSnapCatalog AS DEFAULT;",
                suppressTransaction: true);

            migrationBuilder.Sql(
                "CREATE FULLTEXT INDEX ON Articles(Title, Extract) " +
                "KEY INDEX PK_Articles ON NewsSnapCatalog WITH CHANGE_TRACKING AUTO;",
                suppressTransaction: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP FULLTEXT INDEX ON Articles;", suppressTransaction: true);
            migrationBuilder.Sql("DROP FULLTEXT CATALOG NewsSnapCatalog;", suppressTransaction: true);
        }
    }
}
