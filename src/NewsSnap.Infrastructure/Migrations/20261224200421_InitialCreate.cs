
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NewsSnap.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Readers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DisplayName = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false),
                    PreferredLanguage = table.Column<string>(
                        type: "nvarchar(10)",
                        maxLength: 10,
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Readers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sources",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: false),
                    FeedUrl = table.Column<string>(
                        type: "nvarchar(2048)",
                        maxLength: 2048,
                        nullable: false),
                    Language = table.Column<string>(
                        type: "nvarchar(10)",
                        maxLength: 10,
                        nullable: false),
                    Health = table.Column<string>(
                        type: "nvarchar(30)",
                        maxLength: 30,
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sources", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Stories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Headline = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: false),
                    CategoryId = table.Column<Guid>(
                        type: "uniqueidentifier",
                        nullable: true),
                    Status = table.Column<string>(
                        type: "nvarchar(30)",
                        maxLength: 30,
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stories", x => x.Id);

                    table.ForeignKey(
                        name: "FK_Stories_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Articles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SourceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StoryId = table.Column<Guid>(
                        type: "uniqueidentifier",
                        nullable: true),
                    Title = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: false),
                    Extract = table.Column<string>(
                        type: "nvarchar(4000)",
                        maxLength: 4000,
                        nullable: false),
                    Headline = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: false),
                    Link = table.Column<string>(
                        type: "nvarchar(2048)",
                        maxLength: 2048,
                        nullable: false),
                    Language = table.Column<string>(
                        type: "nvarchar(10)",
                        maxLength: 10,
                        nullable: false),
                    PublishedAt = table.Column<DateTimeOffset>(
                        type: "datetimeoffset",
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Articles", x => x.Id);

                    table.ForeignKey(
                        name: "FK_Articles_Sources_SourceId",
                        column: x => x.SourceId,
                        principalTable: "Sources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);

                    table.ForeignKey(
                        name: "FK_Articles_Stories_StoryId",
                        column: x => x.StoryId,
                        principalTable: "Stories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Interactions",
                columns: table => new
                {
                    ReaderId = table.Column<Guid>(
                        type: "uniqueidentifier",
                        nullable: false),
                    StoryId = table.Column<Guid>(
                        type: "uniqueidentifier",
                        nullable: false),
                    Kind = table.Column<string>(
                        type: "nvarchar(30)",
                        maxLength: 30,
                        nullable: false),
                    OccurredAt = table.Column<DateTimeOffset>(
                        type: "datetimeoffset",
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_Interactions",
                        x => new { x.ReaderId, x.StoryId, x.Kind });

                    table.ForeignKey(
                        name: "FK_Interactions_Readers_ReaderId",
                        column: x => x.ReaderId,
                        principalTable: "Readers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);

                    table.ForeignKey(
                        name: "FK_Interactions_Stories_StoryId",
                        column: x => x.StoryId,
                        principalTable: "Stories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Snaps",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Language = table.Column<string>(
                        type: "nvarchar(10)",
                        maxLength: 10,
                        nullable: false),
                    Text = table.Column<string>(
                        type: "nvarchar(2000)",
                        maxLength: 2000,
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Snaps", x => x.Id);

                    table.ForeignKey(
                        name: "FK_Snaps_Stories_StoryId",
                        column: x => x.StoryId,
                        principalTable: "Stories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Articles_Link",
                table: "Articles",
                column: "Link",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Articles_SourceId",
                table: "Articles",
                column: "SourceId");

            migrationBuilder.CreateIndex(
                name: "IX_Articles_StoryId",
                table: "Articles",
                column: "StoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Interactions_StoryId",
                table: "Interactions",
                column: "StoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Snaps_StoryId_Language",
                table: "Snaps",
                columns: new[] { "StoryId", "Language" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sources_FeedUrl",
                table: "Sources",
                column: "FeedUrl",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Stories_CategoryId",
                table: "Stories",
                column: "CategoryId");

            // Create SQL Server full-text catalog.
            migrationBuilder.Sql("""
                CREATE FULLTEXT CATALOG [FTC_Articles] AS DEFAULT;
                """);

            // Create full-text index on Article Headline and Extract.
            migrationBuilder.Sql("""
                CREATE FULLTEXT INDEX ON [dbo].[Articles]
                (
                    [Headline] LANGUAGE 1033,
                    [Extract] LANGUAGE 1033
                )
                KEY INDEX [PK_Articles]
                ON [FTC_Articles]
                WITH CHANGE_TRACKING AUTO;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Remove full-text index and catalog before dropping Articles.
            migrationBuilder.Sql("""
                DROP FULLTEXT INDEX ON [dbo].[Articles];
                DROP FULLTEXT CATALOG [FTC_Articles];
                """);

            migrationBuilder.DropTable(
                name: "Articles");

            migrationBuilder.DropTable(
                name: "Interactions");

            migrationBuilder.DropTable(
                name: "Snaps");

            migrationBuilder.DropTable(
                name: "Sources");

            migrationBuilder.DropTable(
                name: "Readers");

            migrationBuilder.DropTable(
                name: "Stories");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
