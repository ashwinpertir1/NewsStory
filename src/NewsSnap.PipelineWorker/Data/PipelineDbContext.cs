using Microsoft.EntityFrameworkCore;

using NewsSnap.PipelineWorker.Models;

namespace NewsSnap.PipelineWorker.Data;

public class PipelineDbContext : DbContext
{
    public PipelineDbContext(
        DbContextOptions<PipelineDbContext> options)
        : base(options)
    {
    }

    public DbSet<NewsArticle> Articles => Set<NewsArticle>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NewsArticle>()
            .HasIndex(a => a.Link)
            .IsUnique();

        modelBuilder.Entity<NewsArticle>()
            .Property(a => a.Headline)
            .HasMaxLength(500);

        modelBuilder.Entity<NewsArticle>()
            .Property(a => a.Extract)
            .HasMaxLength(300);
    }
}