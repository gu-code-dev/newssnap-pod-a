using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

using NewsSnap.Domain.Enums;
using NewsSnap.Infrastructure.Persistence;

namespace NewsSnap.Api.Pages.Admin.Moderation;

public sealed class IndexModel(NewsSnapDbContext db) : PageModel
{
    public IReadOnlyList<Row> Items { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var stories = await db.Stories.AsNoTracking()
            .Where(s => s.Status == StoryStatus.Failed)
            .OrderBy(s => s.Id)
            .Take(50)
            .Select(s => new { s.Id, s.Headline })
            .ToListAsync();

        Items = stories.Select(s => new Row(s.Id, s.Headline.Value)).ToList();
    }

    public sealed record Row(Guid Id, string Headline);
}