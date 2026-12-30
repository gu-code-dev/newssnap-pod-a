using Microsoft.EntityFrameworkCore;

using NewsSnap.Domain.Entities;

namespace NewsSnap.Infrastructure.Persistence;

public sealed class NewsSnapDbContext(DbContextOptions<NewsSnapDbContext> options)
    : DbContext(options)
{
    public DbSet<Source> Sources => Set<Source>();
    public DbSet<Article> Articles => Set<Article>();
    public DbSet<Story> Stories => Set<Story>();
    public DbSet<Reader> Readers => Set<Reader>();
    public DbSet<Interaction> Interactions => Set<Interaction>();
    public DbSet<Snap> Snaps => Set<Snap>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Comment> Comments => Set<Comment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NewsSnapDbContext).Assembly);
}