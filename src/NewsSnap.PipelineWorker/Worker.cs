using System.ServiceModel.Syndication;
using System.Text.Json;
using System.Xml;

using NewsSnap.PipelineWorker.Resilience;

namespace NewsSnap.PipelineWorker;

public class Worker(ILogger<Worker> logger) : BackgroundService
{
    private static readonly HttpClient Http = CreateHttpClient();
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    private readonly FeedResilience _resilience = new();

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("NewsSnap/1.0 (+RSS ingest worker)");
        return client;
    }

    private Task<byte[]> DownloadAsync(string url, CancellationToken ct) =>
        _resilience.For(url)
            .ExecuteAsync(async token => await Http.GetByteArrayAsync(url, token), ct)
            .AsTask();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(10));
        do
        {
            try { await IngestAsync(stoppingToken); }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            catch (Exception ex) { logger.LogError(ex, "RSS ingest run failed"); }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task IngestAsync(CancellationToken ct)
    {
        var root = FindRepoRoot();
        var sourcesPath = Path.Combine(root, "config", "sources.json");
        var dataDir = Path.Combine(root, "data");
        Directory.CreateDirectory(dataDir);
        var articlesPath = Path.Combine(dataDir, "articles.json");

        var sources = JsonSerializer.Deserialize<List<FeedSource>>(
            await File.ReadAllTextAsync(sourcesPath, ct), JsonOptions) ?? [];

        var articles = File.Exists(articlesPath)
            ? JsonSerializer.Deserialize<List<IngestedArticle>>(
                await File.ReadAllTextAsync(articlesPath, ct), JsonOptions) ?? []
            : [];
        var seenLinks = articles.Select(a => a.Link).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var added = 0;

        // Start all downloads together, so a slow feed doesn't delay the others
        var downloads = sources
            .Select(s => (Source: s, Download: DownloadAsync(s.Url, ct)))
            .ToList();

        foreach (var (source, download) in downloads)
        {
            try
            {
                using var stream = new MemoryStream(await download);
                using var reader = XmlReader.Create(stream);
                var feed = SyndicationFeed.Load(reader);
                var countForSource = 0;

                foreach (var item in feed.Items)
                {
                    var headline = item.Title?.Text?.Trim();
                    var link = item.Links.FirstOrDefault(l => l.RelationshipType is null or "alternate")?.Uri?.ToString()
                               ?? item.Id;
                    if (string.IsNullOrWhiteSpace(headline) || string.IsNullOrWhiteSpace(link)) continue;
                    if (!seenLinks.Add(link)) continue;

                    var publishedAt = item.PublishDate != default ? item.PublishDate
                        : item.LastUpdatedTime != default ? item.LastUpdatedTime
                        : DateTimeOffset.UtcNow;
                    var rawHtml = item.Summary?.Text
                        ?? (item.Content as TextSyndicationContent)?.Text;

                    articles.Add(new IngestedArticle(
                        source.Name, source.Language, source.Category,
                        headline, link, publishedAt, HtmlCleaner.ToExtract(rawHtml)));
                    countForSource++;
                    added++;
                }
                logger.LogInformation("{Source}: {Count} new articles", source.Name, countForSource);
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                logger.LogWarning(ex, "Feed failed, skipping: {Source} {Url}", source.Name, source.Url);
            }
        }

        articles = articles.OrderByDescending(a => a.PublishedAt).ToList();
        await File.WriteAllTextAsync(articlesPath,
            JsonSerializer.Serialize(articles, JsonOptions), ct);
        await ExportPairsAsync(Path.Combine(dataDir, "pairs.csv"), articles, ct);

        logger.LogInformation(
            "Ingest summary: {Sources} sources, {Added} new, {Total} total articles stored",
            sources.Count, added, articles.Count);
    }

    private static async Task ExportPairsAsync(string path, List<IngestedArticle> articles, CancellationToken ct)
    {
        if (File.Exists(path)) return; // never overwrite hand-added labels
        var lines = new List<string> { "headline1,link1,headline2,link2,label" };
        foreach (var group in articles.GroupBy(a => (a.Language, a.Category)))
        {
            var items = group.Take(21).ToList();
            for (var i = 0; i + 1 < items.Count && lines.Count <= 200; i++)
            {
                lines.Add(string.Join(",",
                    Csv(items[i].Headline), Csv(items[i].Link),
                    Csv(items[i + 1].Headline), Csv(items[i + 1].Link), ""));
            }
        }
        await File.WriteAllLinesAsync(path, lines, new System.Text.UTF8Encoding(true), ct);
    }

    private static string Csv(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "config", "sources.json")))
                return dir.FullName;
            dir = dir.Parent;
        }
        throw new FileNotFoundException("config/sources.json not found. Run from the repo root.");
    }
}