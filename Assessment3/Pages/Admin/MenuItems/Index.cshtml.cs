using Assessment3.Data;
using Assessment3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Assessment3.Pages.Admin.MenuItems;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public List<MenuItem> MenuItems { get; set; } = new();

    public IndexModel(ApplicationDbContext db) => _db = db;

    public async Task OnGetAsync()
    {
        MenuItems = await _db.MenuItems.OrderBy(m => m.Category).ThenBy(m => m.Name).ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var item = await _db.MenuItems.FindAsync(id);
        if (item != null) { _db.MenuItems.Remove(item); await _db.SaveChangesAsync(); }
        TempData["Success"] = "Menu item deleted.";
        return RedirectToPage();
    }
}
