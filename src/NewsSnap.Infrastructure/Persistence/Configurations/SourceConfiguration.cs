
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using NewsSnap.Domain.Entities;
using NewsSnap.Domain.Enums;

namespace NewsSnap.Infrastructure.Persistence.Configurations;

public sealed class SourceConfiguration : IEntityTypeConfiguration<Source>
{
    public void Configure(EntityTypeBuilder<Source> builder)
    {
        builder.ToTable("Sources");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(s => s.FeedUrl)
            .IsRequired()
            .HasConversion(
                uri => uri.ToString(),
                value => new Uri(value))
            .HasMaxLength(2048);

        builder.Property(s => s.Language)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(s => s.Health)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.HasIndex(s => s.FeedUrl)
            .IsUnique();

        builder.HasData(
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000001"), Name = "BBC World", FeedUrl = new Uri("https://feeds.bbci.co.uk/news/world/rss.xml"), Language = "en", Health = SourceHealth.Healthy },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000002"), Name = "BBC Technology", FeedUrl = new Uri("https://feeds.bbci.co.uk/news/technology/rss.xml"), Language = "en", Health = SourceHealth.Healthy },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000003"), Name = "NPR News", FeedUrl = new Uri("https://feeds.npr.org/1001/rss.xml"), Language = "en", Health = SourceHealth.Healthy },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000004"), Name = "New York Times World", FeedUrl = new Uri("https://rss.nytimes.com/services/xml/rss/nyt/World.xml"), Language = "en", Health = SourceHealth.Healthy },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000005"), Name = "New York Times Technology", FeedUrl = new Uri("https://rss.nytimes.com/services/xml/rss/nyt/Technology.xml"), Language = "en", Health = SourceHealth.Healthy },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000006"), Name = "The Guardian World", FeedUrl = new Uri("https://www.theguardian.com/world/rss"), Language = "en", Health = SourceHealth.Healthy },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000007"), Name = "The Guardian Technology", FeedUrl = new Uri("https://www.theguardian.com/technology/rss"), Language = "en", Health = SourceHealth.Healthy },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000008"), Name = "CNN World", FeedUrl = new Uri("http://rss.cnn.com/rss/edition_world.rss"), Language = "en", Health = SourceHealth.Healthy },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000009"), Name = "CNN Technology", FeedUrl = new Uri("http://rss.cnn.com/rss/edition_technology.rss"), Language = "en", Health = SourceHealth.Healthy },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000010"), Name = "Al Jazeera", FeedUrl = new Uri("https://www.aljazeera.com/xml/rss/all.xml"), Language = "en", Health = SourceHealth.Healthy },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000011"), Name = "The Verge", FeedUrl = new Uri("https://www.theverge.com/rss/index.xml"), Language = "en", Health = SourceHealth.Healthy },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000012"), Name = "TechCrunch", FeedUrl = new Uri("https://techcrunch.com/feed/"), Language = "en", Health = SourceHealth.Healthy },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000013"), Name = "Ars Technica", FeedUrl = new Uri("https://feeds.arstechnica.com/arstechnica/index"), Language = "en", Health = SourceHealth.Healthy },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000014"), Name = "Wired", FeedUrl = new Uri("https://www.wired.com/feed/rss"), Language = "en", Health = SourceHealth.Healthy },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000015"), Name = "Engadget", FeedUrl = new Uri("https://www.engadget.com/rss.xml"), Language = "en", Health = SourceHealth.Healthy },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000016"), Name = "Polygon", FeedUrl = new Uri("https://www.polygon.com/rss/index.xml"), Language = "en", Health = SourceHealth.Healthy },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000017"), Name = "ESPN News", FeedUrl = new Uri("https://www.espn.com/espn/rss/news"), Language = "en", Health = SourceHealth.Healthy },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000018"), Name = "NASA News", FeedUrl = new Uri("https://www.nasa.gov/rss/dyn/breaking_news.rss"), Language = "en", Health = SourceHealth.Healthy },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000019"), Name = "ScienceDaily", FeedUrl = new Uri("https://www.sciencedaily.com/rss/all.xml"), Language = "en", Health = SourceHealth.Healthy },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000020"), Name = "CNBC News", FeedUrl = new Uri("https://www.cnbc.com/id/100003114/device/rss/rss.html"), Language = "en", Health = SourceHealth.Healthy }
        );
    }
}
