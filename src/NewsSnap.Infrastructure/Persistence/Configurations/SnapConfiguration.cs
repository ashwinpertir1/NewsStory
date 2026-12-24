
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NewsSnap.Domain.Entities;

namespace NewsSnap.Infrastructure.Persistence.Configurations;

public sealed class SnapConfiguration : IEntityTypeConfiguration<Snap>
{
    public void Configure(EntityTypeBuilder<Snap> builder)
    {
        builder.ToTable("Snaps");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.StoryId)
            .IsRequired();

        builder.Property(s => s.Language)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(s => s.Text)
            .IsRequired()
            .HasMaxLength(2000);

        builder.HasOne<Story>()
            .WithMany()
            .HasForeignKey(s => s.StoryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(s => new { s.StoryId, s.Language })
            .IsUnique();
    }
}
