
using Microsoft.EntityFrameworkCore;
using NewsSnap.Domain.Entities;

namespace NewsSnap.Infrastructure.Persistence;

public sealed class NewsSnapDbContext : DbContext
{
    public NewsSnapDbContext(DbContextOptions<NewsSnapDbContext> options)
        : base(options)
    {
    }

    public DbSet<Source> Sources => Set<Source>();
    public DbSet<Article> Articles => Set<Article>();
    public DbSet<Story> Stories => Set<Story>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Reader> Readers => Set<Reader>();
    public DbSet<Interaction> Interactions => Set<Interaction>();
    public DbSet<Snap> Snaps => Set<Snap>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(NewsSnapDbContext).Assembly);
    }
}
