using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

using NewsSnap.Domain.Entities;
using NewsSnap.Infrastructure.Persistence;

namespace NewsSnap.Api.Pages.Admin.Sources;

public sealed class IndexModel(NewsSnapDbContext db) : PageModel
{
    public IReadOnlyList<Source> Items { get; private set; } = [];

    public async Task OnGetAsync() =>
                Items = await db.Sources.AsNoTracking().Where(s => !s.IsRemoved).OrderBy(s => s.Name).ToListAsync();
}