namespace NewsSnap.PipelineWorker;

public sealed record FeedSource(string Name, string Url, string Language, string Category);

public sealed record IngestedArticle(
    string SourceName,
    string Language,
    string Category,
    string Headline,
    string Link,
    DateTimeOffset PublishedAt,
    string Extract);
