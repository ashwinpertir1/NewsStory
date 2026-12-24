
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NewsSnap.Domain.Entities;

namespace NewsSnap.Infrastructure.Persistence.Configurations;

public sealed class ReaderConfiguration : IEntityTypeConfiguration<Reader>
{
    public void Configure(EntityTypeBuilder<Reader> builder)
    {
        builder.ToTable("Readers");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.DisplayName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(r => r.PreferredLanguage)
            .IsRequired()
            .HasMaxLength(10);
    }
}
