using Assessment3.Data;
using Assessment3.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Assessment3.Pages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public List<MenuItem> FeaturedItems { get; set; } = new();

    public IndexModel(ApplicationDbContext db) => _db = db;

    public async Task OnGetAsync()
    {
        FeaturedItems = await _db.MenuItems
            .Where(m => m.IsFeatured && m.IsAvailable)
            .Take(4)
            .ToListAsync();
    }
}
