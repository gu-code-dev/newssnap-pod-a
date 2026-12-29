using Microsoft.EntityFrameworkCore;

using NewsSnap.Application.Feed;
using NewsSnap.Domain.Enums;

namespace NewsSnap.Infrastructure.Persistence;

public sealed class StoryReadStore(NewsSnapDbContext db) : IStoryReadStore
{
    public async Task<IReadOnlyList<StorySummaryDto>> GetFeedAsync(
        string? category, string? lang, FeedCursor? after, int take, CancellationToken ct)
    {
        var query = db.Stories.AsNoTracking()
            .Where(s => s.Status == StoryStatus.Ready && s.ReadyAt != null);

        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(s => db.Categories.Any(c => c.Id == s.CategoryId && c.Name == category));
        }

        if (!string.IsNullOrEmpty(lang))
        {
            query = query.Where(s => db.Snaps.Any(
                x => EF.Property<Guid?>(x, "StoryId") == s.Id && x.Language == lang));
        }

        if (after is not null)
        {
            query = query.Where(s => s.ReadyAt < after.ReadyAt
                || (s.ReadyAt == after.ReadyAt && s.Id.CompareTo(after.Id) < 0));
        }

        var ids = await query
            .OrderByDescending(s => s.ReadyAt)
            .ThenByDescending(s => s.Id)
            .Select(s => s.Id)
            .Take(take)
            .ToListAsync(ct);

        return await LoadSummariesAsync(ids, lang, ct);
    }

    public async Task<IReadOnlyList<StorySummaryDto>> SearchAsync(
        string terms, string? lang, int take, CancellationToken ct)
    {
        // Headline matches come first, then the full-text rank. Every value is a SQL parameter.
        var ids = await db.Database.SqlQuery<Guid>($"""
            SELECT TOP({take}) s.Id AS Value
            FROM Stories s
            JOIN Articles a ON a.StoryId = s.Id
            JOIN CONTAINSTABLE(Articles, (Title, Extract), {terms}) hit ON hit.[KEY] = a.Id
            LEFT JOIN CONTAINSTABLE(Articles, Title, {terms}) head ON head.[KEY] = a.Id
            WHERE s.Status = 'Ready' AND s.ReadyAt IS NOT NULL
            GROUP BY s.Id, s.ReadyAt
            ORDER BY MAX(head.[RANK]) DESC, MAX(hit.[RANK]) DESC, s.ReadyAt DESC, s.Id DESC
            """).ToListAsync(ct);

        return await LoadSummariesAsync(ids, lang, ct);
    }

    public async Task<StoryDetailDto?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var story = await db.Stories.AsNoTracking()
            .Include(s => s.Articles)
            .ThenInclude(a => a.Source)
            .FirstOrDefaultAsync(s => s.Id == id && s.Status == StoryStatus.Ready, ct);

        if (story is null)
        {
            return null;
        }

        var category = await db.Categories
            .Where(c => c.Id == story.CategoryId)
            .Select(c => c.Name)
            .FirstOrDefaultAsync(ct);

        var snaps = await db.Snaps
            .Where(x => EF.Property<Guid?>(x, "StoryId") == id)
            .OrderBy(x => x.Language)
            .Select(x => new SnapDto(x.Language, x.Text))
            .ToListAsync(ct);

        var articles = story.Articles.OrderBy(a => a.PublishedAt).ThenBy(a => a.Id).ToList();
        var sources = articles
            .Select(a => new StorySourceDto(a.Source.Name, a.Title, a.Link, a.PublishedAt))
            .ToList();

        return new StoryDetailDto(
            story.Id, sources.FirstOrDefault()?.Title ?? story.Headline.Value, category, sources, snaps);
    }

    // Keeps the order of the ids. One query for the whole page.
    private async Task<IReadOnlyList<StorySummaryDto>> LoadSummariesAsync(
        List<Guid> ids, string? lang, CancellationToken ct)
    {
        var language = string.IsNullOrEmpty(lang) ? FeedLimits.DefaultLanguage : lang;

        var rows = await db.Stories.AsNoTracking()
            .Where(s => ids.Contains(s.Id))
            .Select(s => new
            {
                s.Id,
                s.ReadyAt,
                Title = s.Articles
                    .OrderBy(a => a.PublishedAt)
                    .ThenBy(a => a.Id)
                    .Select(a => a.Title)
                    .FirstOrDefault(),
                Category = db.Categories
                    .Where(c => c.Id == s.CategoryId)
                    .Select(c => c.Name)
                    .FirstOrDefault(),
                Snap = db.Snaps
                    .Where(x => EF.Property<Guid?>(x, "StoryId") == s.Id && x.Language == language)
                    .OrderBy(x => x.Id)
                    .Select(x => x.Text)
                    .FirstOrDefault(),
                SourceCount = s.Articles.Select(a => a.Source.Id).Distinct().Count()
            })
            .ToDictionaryAsync(r => r.Id, ct);

        return ids
            .Where(rows.ContainsKey)
            .Select(id => rows[id])
            .Select(r => new StorySummaryDto(
                r.Id, r.Title ?? string.Empty, r.Category, r.Snap, r.SourceCount, r.ReadyAt!.Value))
            .ToList();
    }
}