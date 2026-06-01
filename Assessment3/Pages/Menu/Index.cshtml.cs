using Assessment3.Data;
using Assessment3.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Assessment3.Pages.Menu;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public List<MenuItem> MenuItems { get; set; } = new();
    public List<string> Categories { get; set; } = new();
    public string? SelectedCategory { get; set; }

    public IndexModel(ApplicationDbContext db) => _db = db;

    public async Task OnGetAsync(string? category)
    {
        SelectedCategory = category;
        Categories = await _db.MenuItems
            .Select(m => m.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

        var query = _db.MenuItems.AsQueryable();
        if (!string.IsNullOrEmpty(category))
            query = query.Where(m => m.Category == category);

        MenuItems = await query.OrderBy(m => m.Category).ThenBy(m => m.Name).ToListAsync();
    }
}
