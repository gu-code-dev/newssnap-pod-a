using System.Globalization;
using System.Text;
using System.Text.Json;

// Usage: dotnet run --project tools/NewsSnap.DataGen -- readers --seed 42 [--count 500]
if (args.Length == 0 || args[0] != "readers")
{
    Console.WriteLine("Usage: DataGen readers --seed 42 [--count 500]");
    return 1;
}

var seed = GetIntArg("--seed", 42);
var count = GetIntArg("--count", 500);
var readerRng = new Random(seed); // readers only: same seed = same readers for everyone
var interactionRng = new Random(seed + 1); // interactions only, must not change the readers

var firstNames = new[] { "Aarav", "Ananya", "Arjun", "Diya", "Ishaan", "Kavya", "Kabir", "Meera", "Nitin", "Priya", "Rahul", "Sara", "Vikram", "Zoya", "Aditya", "Neha" };
var lastNames = new[] { "Sharma", "Verma", "Khan", "Patel", "Singh", "Gupta", "Iyer", "Das", "Yadav", "Malik" };
var languages = new[] { "en", "en", "en", "hi", "hi", "ur", "es" }; // weighted
var categories = new[] { "general", "india", "world", "technology", "sports" };
var baseDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

// Use real ingested articles if available, so interactions point at real links.
var articles = LoadArticles();
Console.WriteLine(articles.Count > 0
    ? $"Using {articles.Count} ingested articles from data/articles.json"
    : "No data/articles.json found, using synthetic article links");

Directory.CreateDirectory("data");
var readerLines = new List<string> { "reader_id,email,display_name,language,preferred_categories" };
var interactionLines = new List<string> { "reader_id,article_link,category,language,type,created_at" };
var typeCounts = new Dictionary<string, int>();

for (var i = 1; i <= count; i++)
{
    var readerId = DeterministicGuid(readerRng);
    var name = $"{firstNames[readerRng.Next(firstNames.Length)]} {lastNames[readerRng.Next(lastNames.Length)]}";
    var language = languages[readerRng.Next(languages.Length)];
    // Each reader likes 2 categories. This pattern is what the recommender will learn.
    var preferred = categories.OrderBy(_ => readerRng.Next()).Take(2).ToArray();
    readerLines.Add(string.Join(",", readerId, $"reader{i}@example.com", Csv(name), language, Csv(string.Join(";", preferred))));

    var interactionCount = interactionRng.Next(5, 31);
    for (var j = 0; j < interactionCount; j++)
    {
        var article = PickArticle(interactionRng, articles, language, preferred, categories);
        var roll = interactionRng.NextDouble();
        var type = roll < 0.60 ? "Like" : roll < 0.85 ? "Save" : "Share"; // Save = bookmark
        typeCounts[type] = typeCounts.GetValueOrDefault(type) + 1;
        var createdAt = baseDate.AddDays(interactionRng.Next(0, 30)).AddMinutes(interactionRng.Next(0, 1440));
        interactionLines.Add(string.Join(",", readerId, Csv(article.Link), article.Category, article.Language, type,
            createdAt.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)));
    }
}

await File.WriteAllLinesAsync("data/readers.csv", readerLines, new UTF8Encoding(true));
await File.WriteAllLinesAsync("data/interactions.csv", interactionLines, new UTF8Encoding(true));

Console.WriteLine($"Seed {seed}: generated {count} readers and {interactionLines.Count - 1} interactions");
foreach (var pair in typeCounts.OrderBy(p => p.Key))
    Console.WriteLine($"  {pair.Key}: {pair.Value}");
Console.WriteLine("Wrote data/readers.csv and data/interactions.csv");
return 0;

int GetIntArg(string name, int fallback)
{
    var index = Array.IndexOf(args, name);
    return index >= 0 && index + 1 < args.Length && int.TryParse(args[index + 1], out var value) ? value : fallback;
}

static Guid DeterministicGuid(Random rng)
{
    var bytes = new byte[16];
    rng.NextBytes(bytes);
    return new Guid(bytes);
}

static string Csv(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";

static List<(string Link, string Category, string Language)> LoadArticles()
{
    var result = new List<(string, string, string)>();
    if (!File.Exists("data/articles.json")) return result;
    using var doc = JsonDocument.Parse(File.ReadAllText("data/articles.json"));
    foreach (var el in doc.RootElement.EnumerateArray())
    {
        result.Add((
            el.GetProperty("Link").GetString() ?? "",
            el.GetProperty("Category").GetString() ?? "general",
            el.GetProperty("Language").GetString() ?? "en"));
    }
    return result;
}

static (string Link, string Category, string Language) PickArticle(
    Random rng, List<(string Link, string Category, string Language)> articles,
    string language, string[] preferred, string[] categories)
{
    if (articles.Count == 0)
    {
        var category = rng.NextDouble() < 0.70 ? preferred[rng.Next(preferred.Length)] : categories[rng.Next(categories.Length)];
        return ($"https://example.com/articles/{rng.Next(1, 1000)}", category, language);
    }
    // 70% of the time pick from preferred category + reader language: learnable pattern, not pure noise.
    var pool = rng.NextDouble() < 0.70
        ? articles.Where(a => a.Language == language && preferred.Contains(a.Category)).ToList()
        : articles;
    if (pool.Count == 0) pool = articles.Where(a => a.Language == language).ToList();
    if (pool.Count == 0) pool = articles;
    return pool[rng.Next(pool.Count)];
}