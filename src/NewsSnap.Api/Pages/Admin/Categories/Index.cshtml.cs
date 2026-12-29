using System.ComponentModel.DataAnnotations;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

using NewsSnap.Domain.Entities;
using NewsSnap.Infrastructure.Persistence;

namespace NewsSnap.Api.Pages.Admin.Categories;

public sealed class IndexModel(NewsSnapDbContext db) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public IReadOnlyList<Category> Items { get; private set; } = [];

    public Task OnGetAsync() => LoadAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        var name = Input.Name?.Trim() ?? "";

        if (ModelState.IsValid && await db.Categories.AnyAsync(c => c.Name == name))
        {
            ModelState.AddModelError("Input.Name", "This category already exists.");
        }

        if (!ModelState.IsValid)
        {
            await LoadAsync();
            return Page();
        }

        db.Categories.Add(Category.Create(name));
        await db.SaveChangesAsync();
        TempData["Success"] = "Category saved.";
        return RedirectToPage();
    }

    private async Task LoadAsync() =>
        Items = await db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();

    public sealed class InputModel
    {
        [Required, StringLength(100)]
        public string? Name { get; set; }
    }
}