using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using NewsSnap.Domain.Entities;
using NewsSnap.Domain.ValueObjects;

namespace NewsSnap.Infrastructure.Persistence;

public sealed class SourceConfiguration : IEntityTypeConfiguration<Source>
{
    public void Configure(EntityTypeBuilder<Source> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).HasMaxLength(200);
        b.Property(x => x.FeedUrl).HasMaxLength(800);
        b.Property(x => x.Health).HasConversion<string>().HasMaxLength(20);
        b.HasIndex(x => x.FeedUrl).IsUnique();
    }
}

public sealed class ArticleConfiguration : IEntityTypeConfiguration<Article>
{
    public void Configure(EntityTypeBuilder<Article> b)
    {
        b.HasKey(x => x.Id);
        b.HasIndex("StoryId", "SourceId");

        b.HasIndex("SourceId", nameof(Article.PublishedAt));
        b.Property(x => x.Title).HasMaxLength(500);
        b.Property(x => x.Link).HasMaxLength(800);
        b.Property(x => x.Extract).HasMaxLength(2000);
        b.Property(x => x.NormalisedHeadline)
            .HasConversion(h => h.Value, v => NormalisedHeadline.Create(v))
            .HasMaxLength(500);
        b.HasIndex(x => x.Link).IsUnique();
        b.HasIndex(x => x.PublishedAt);
        b.HasOne(x => x.Source).WithMany().HasForeignKey("SourceId")
            .IsRequired().OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class StoryConfiguration : IEntityTypeConfiguration<Story>
{
    public void Configure(EntityTypeBuilder<Story> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Headline)
            .HasConversion(h => h.Value, v => NormalisedHeadline.Create(v))
            .HasMaxLength(500);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Ignore(x => x.Sources);
        b.HasIndex(x => new { x.Status, x.ReadyAt, x.Id });
        b.HasMany(x => x.Articles).WithOne().HasForeignKey("StoryId")
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Category>().WithMany().HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public sealed class ReaderConfiguration : IEntityTypeConfiguration<Reader>
{
    public void Configure(EntityTypeBuilder<Reader> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Email).HasMaxLength(320);
        b.Property(x => x.DisplayName).HasMaxLength(100);
        b.HasIndex(x => x.Email).IsUnique();
    }
}

public sealed class InteractionConfiguration
    : IEntityTypeConfiguration<Interaction>
{
    public void Configure(EntityTypeBuilder<Interaction> b)
    {
        b.HasKey(x => new { x.ReaderId, x.StoryId, x.Type });

        b.Property(x => x.Type).HasColumnName("Kind")
            .HasConversion<string>().HasMaxLength(20);

        b.Property(x => x.Id);
        b.Property(x => x.CreatedAt);

        b.HasOne<Reader>().WithMany()
            .HasForeignKey(x => x.ReaderId);

        b.HasOne<Story>().WithMany()
            .HasForeignKey(x => x.StoryId);

        b.HasIndex(x => new { x.Type, x.CreatedAt, x.StoryId });
    }
}

public sealed class SnapConfiguration : IEntityTypeConfiguration<Snap>
{
    public void Configure(EntityTypeBuilder<Snap> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Language).HasMaxLength(10);
        b.Property(x => x.Text).HasMaxLength(1000);
        b.HasOne<Story>().WithMany().HasForeignKey("StoryId");
    }
}

public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).HasMaxLength(100);
        b.HasIndex(x => x.Name).IsUnique();
    }
}
public sealed class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Text).HasMaxLength(Comment.MaxTextLength);
        b.Ignore(x => x.IsRemoved);
        b.HasIndex(x => new { x.StoryId, x.CreatedAt, x.Id });
        b.HasOne<Story>().WithMany().HasForeignKey(x => x.StoryId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Reader>().WithMany().HasForeignKey(x => x.ReaderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}