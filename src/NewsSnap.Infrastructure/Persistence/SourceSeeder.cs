using System.Text.Json;

using Microsoft.EntityFrameworkCore;

using NewsSnap.Domain.Entities;

namespace NewsSnap.Infrastructure.Persistence;

public static class SourceSeeder
{
    private sealed record SeedSource(string Name, string Url);

    public static async Task SeedAsync(NewsSnapDbContext db, string path)
    {
        var json = await File.ReadAllTextAsync(path);
        var items = JsonSerializer.Deserialize<List<SeedSource>>(
            json, JsonSerializerOptions.Web) ?? [];

        var existing = (await db.Sources.Select(s => s.FeedUrl).ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var item in items)
        {
            if (existing.Add(item.Url))
                db.Sources.Add(Source.Create(item.Name, item.Url));
        }

        await db.SaveChangesAsync();
    }
}