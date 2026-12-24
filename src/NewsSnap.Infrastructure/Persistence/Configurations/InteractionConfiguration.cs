
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NewsSnap.Domain.Entities;

namespace NewsSnap.Infrastructure.Persistence.Configurations;

public sealed class InteractionConfiguration : IEntityTypeConfiguration<Interaction>
{
    public void Configure(EntityTypeBuilder<Interaction> builder)
    {
        builder.ToTable("Interactions");

        // Interaction uses a composite key, not the inherited Id.
        builder.Ignore(i => i.Id);

        builder.HasKey(i => new
        {
            i.ReaderId,
            i.StoryId,
            i.Type
        });

        builder.Property(i => i.ReaderId)
            .IsRequired();

        builder.Property(i => i.StoryId)
            .IsRequired();

        builder.Property(i => i.Type)
            .HasColumnName("Kind")
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(i => i.OccurredAt)
            .IsRequired();

        builder.HasOne<Reader>()
            .WithMany()
            .HasForeignKey(i => i.ReaderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Story>()
            .WithMany()
            .HasForeignKey(i => i.StoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
