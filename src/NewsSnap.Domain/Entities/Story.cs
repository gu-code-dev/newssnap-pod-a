
using NewsSnap.Domain.Enums;
using NewsSnap.Domain.Exceptions;
using NewsSnap.Domain.ValueObjects;

namespace NewsSnap.Domain.Entities;

public sealed class Story
{
    private readonly List<Article> _articles = [];

    public Guid Id { get; private set; }

    public NormalisedHeadline Headline { get; private set; }

    public StoryStatus Status { get; private set; }

    // When the story entered the feed. Never changes, so feed cursors stay stable.
    public DateTimeOffset? ReadyAt { get; private set; }

    public Guid? CategoryId { get; private set; }

    public void AssignCategory(Guid categoryId) => CategoryId = categoryId;

    public IReadOnlyCollection<Article> Articles => _articles.AsReadOnly();

    private Story()   // used by EF Core
    {
        Headline = null!;
    }

    public IReadOnlyCollection<Source> Sources =>
        _articles.Select(a => a.Source)
            .DistinctBy(s => s.Id)
            .ToList()
            .AsReadOnly();

    private Story(Article article)
    {
        Id = Guid.NewGuid();
        Headline = article.NormalisedHeadline;
        Status = StoryStatus.Processing;
        _articles.Add(article);
    }

    public static Story Create(Article article)
    {
        ArgumentNullException.ThrowIfNull(article);

        return new Story(article);
    }

    public void AddArticle(Article article)
    {
        ArgumentNullException.ThrowIfNull(article);

        if (_articles.Any(a =>
            string.Equals(a.Link, article.Link,
                StringComparison.OrdinalIgnoreCase)))
        {
            throw new DuplicateArticleException(
                $"An article with link '{article.Link}' already exists in this story.");
        }

        _articles.Add(article);
    }

    public void MarkAsReady()
    {
        if (Status != StoryStatus.Processing)
        {
            throw new InvalidOperationException(
                "Only processing stories can be marked as ready.");
        }

        Status = StoryStatus.Ready;
        ReadyAt = DateTimeOffset.UtcNow;
    }

    public void MarkAsFailed()
    {
        if (Status != StoryStatus.Processing)
        {
            throw new InvalidOperationException(
                "Only processing stories can be marked as failed.");
        }

        Status = StoryStatus.Failed;
    }
}