
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using NewsSnap.Domain.Entities;
using NewsSnap.Domain.ValueObjects;

namespace NewsSnap.Infrastructure.Persistence.Configurations;

public sealed class StoryConfiguration : IEntityTypeConfiguration<Story>
{
    public void Configure(EntityTypeBuilder<Story> builder)
    {
        builder.ToTable("Stories");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Headline)
            .IsRequired()
            .HasConversion(
                headline => headline.Value,
                value => NormalisedHeadline.From(value))
            .HasMaxLength(500);

        builder.Property(s => s.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(s => s.CategoryId)
            .IsRequired(false);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(s => s.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(s => s.Articles)
            .WithOne()
            .HasForeignKey(a => a.StoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(s => s.Articles)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
