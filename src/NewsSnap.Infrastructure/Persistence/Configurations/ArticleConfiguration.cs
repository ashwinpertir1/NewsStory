
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NewsSnap.Domain.Entities;
using NewsSnap.Domain.ValueObjects;

namespace NewsSnap.Infrastructure.Persistence.Configurations;

public sealed class ArticleConfiguration : IEntityTypeConfiguration<Article>
{
    public void Configure(EntityTypeBuilder<Article> builder)
    {
        builder.ToTable("Articles");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.SourceId)
            .IsRequired();

        builder.Property(a => a.Title)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(a => a.Extract)
            .IsRequired()
            .HasMaxLength(4000);

        builder.Property(a => a.Headline)
            .IsRequired()
            .HasConversion(
                headline => headline.Value,
                value => NormalisedHeadline.From(value))
            .HasMaxLength(500);

        builder.Property(a => a.Link)
            .IsRequired()
            .HasConversion(
                uri => uri.ToString(),
                value => new Uri(value))
            .HasMaxLength(2048);

        builder.Property(a => a.Language)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(a => a.PublishedAt)
            .IsRequired();

        // One source can have many articles.
        builder.HasOne<Source>()
            .WithMany()
            .HasForeignKey(a => a.SourceId)
            .OnDelete(DeleteBehavior.Restrict);

        // Prevent storing the same article URL twice.
        builder.HasIndex(a => a.Link)
            .IsUnique();
    }
}
