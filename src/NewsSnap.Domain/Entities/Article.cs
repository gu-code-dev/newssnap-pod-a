using NewsSnap.Domain.ValueObjects;

namespace NewsSnap.Domain.Entities;

public sealed class Article
{
    public Guid Id { get; private set; }

    public Source Source { get; private set; }

    public string Title { get; private set; }

    public string Link { get; private set; }

    public NormalisedHeadline NormalisedHeadline { get; private set; }

    public DateTimeOffset PublishedAt { get; private set; }

    private Article(
        Source source,
        string title,
        string link,
        DateTimeOffset publishedAt)
    {
        Id = Guid.NewGuid();
        Source = source;
        Title = title.Trim();
        Link = link;
        NormalisedHeadline = NormalisedHeadline.Create(title);
        PublishedAt = publishedAt;
    }

    public static Article Create(
        Source source,
        string title,
        string link,
        DateTimeOffset publishedAt)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(link);

        if (!Uri.TryCreate(link, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp &&
             uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException(
                "Article link must be a valid HTTP or HTTPS URL.",
                nameof(link));
        }

        return new Article(source, title, link, publishedAt);
    }
}