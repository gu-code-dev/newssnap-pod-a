using Microsoft.EntityFrameworkCore;

using NewsSnap.Domain.Entities;
using NewsSnap.Infrastructure.Identity;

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
    public DbSet<UserAccount> Users => Set<UserAccount>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NewsSnapDbContext).Assembly);
}