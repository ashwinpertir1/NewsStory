using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NewsSnap.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedNewsSources : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Sources",
                columns: new[] { "Id", "FeedUrl", "Health", "Language", "Name" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), "https://feeds.bbci.co.uk/news/world/rss.xml", "Healthy", "en", "BBC World" },
                    { new Guid("10000000-0000-0000-0000-000000000002"), "https://feeds.bbci.co.uk/news/technology/rss.xml", "Healthy", "en", "BBC Technology" },
                    { new Guid("10000000-0000-0000-0000-000000000003"), "https://feeds.npr.org/1001/rss.xml", "Healthy", "en", "NPR News" },
                    { new Guid("10000000-0000-0000-0000-000000000004"), "https://rss.nytimes.com/services/xml/rss/nyt/World.xml", "Healthy", "en", "New York Times World" },
                    { new Guid("10000000-0000-0000-0000-000000000005"), "https://rss.nytimes.com/services/xml/rss/nyt/Technology.xml", "Healthy", "en", "New York Times Technology" },
                    { new Guid("10000000-0000-0000-0000-000000000006"), "https://www.theguardian.com/world/rss", "Healthy", "en", "The Guardian World" },
                    { new Guid("10000000-0000-0000-0000-000000000007"), "https://www.theguardian.com/technology/rss", "Healthy", "en", "The Guardian Technology" },
                    { new Guid("10000000-0000-0000-0000-000000000008"), "http://rss.cnn.com/rss/edition_world.rss", "Healthy", "en", "CNN World" },
                    { new Guid("10000000-0000-0000-0000-000000000009"), "http://rss.cnn.com/rss/edition_technology.rss", "Healthy", "en", "CNN Technology" },
                    { new Guid("10000000-0000-0000-0000-000000000010"), "https://www.aljazeera.com/xml/rss/all.xml", "Healthy", "en", "Al Jazeera" },
                    { new Guid("10000000-0000-0000-0000-000000000011"), "https://www.theverge.com/rss/index.xml", "Healthy", "en", "The Verge" },
                    { new Guid("10000000-0000-0000-0000-000000000012"), "https://techcrunch.com/feed/", "Healthy", "en", "TechCrunch" },
                    { new Guid("10000000-0000-0000-0000-000000000013"), "https://feeds.arstechnica.com/arstechnica/index", "Healthy", "en", "Ars Technica" },
                    { new Guid("10000000-0000-0000-0000-000000000014"), "https://www.wired.com/feed/rss", "Healthy", "en", "Wired" },
                    { new Guid("10000000-0000-0000-0000-000000000015"), "https://www.engadget.com/rss.xml", "Healthy", "en", "Engadget" },
                    { new Guid("10000000-0000-0000-0000-000000000016"), "https://www.polygon.com/rss/index.xml", "Healthy", "en", "Polygon" },
                    { new Guid("10000000-0000-0000-0000-000000000017"), "https://www.espn.com/espn/rss/news", "Healthy", "en", "ESPN News" },
                    { new Guid("10000000-0000-0000-0000-000000000018"), "https://www.nasa.gov/rss/dyn/breaking_news.rss", "Healthy", "en", "NASA News" },
                    { new Guid("10000000-0000-0000-0000-000000000019"), "https://www.sciencedaily.com/rss/all.xml", "Healthy", "en", "ScienceDaily" },
                    { new Guid("10000000-0000-0000-0000-000000000020"), "https://www.cnbc.com/id/100003114/device/rss/rss.html", "Healthy", "en", "CNBC News" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Sources",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Sources",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Sources",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Sources",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Sources",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Sources",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Sources",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Sources",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000008"));

            migrationBuilder.DeleteData(
                table: "Sources",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000009"));

            migrationBuilder.DeleteData(
                table: "Sources",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000010"));

            migrationBuilder.DeleteData(
                table: "Sources",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000011"));

            migrationBuilder.DeleteData(
                table: "Sources",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000012"));

            migrationBuilder.DeleteData(
                table: "Sources",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000013"));

            migrationBuilder.DeleteData(
                table: "Sources",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000014"));

            migrationBuilder.DeleteData(
                table: "Sources",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000015"));

            migrationBuilder.DeleteData(
                table: "Sources",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000016"));

            migrationBuilder.DeleteData(
                table: "Sources",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000017"));

            migrationBuilder.DeleteData(
                table: "Sources",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000018"));

            migrationBuilder.DeleteData(
                table: "Sources",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000019"));

            migrationBuilder.DeleteData(
                table: "Sources",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"));
        }
    }
}
