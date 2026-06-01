using System.ComponentModel.DataAnnotations;
using Assessment3.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Assessment3.Pages.Admin.MenuItems;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _db;

    [BindProperty, Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [BindProperty]
    public string? Description { get; set; }

    [BindProperty, Required, Range(0.01, 9999.99)]
    public decimal Price { get; set; }

    [BindProperty, Required]
    public string Category { get; set; } = string.Empty;

    [BindProperty]
    public string? ImageUrl { get; set; }

    [BindProperty]
    public bool IsAvailable { get; set; }

    [BindProperty]
    public bool IsFeatured { get; set; }

    public EditModel(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await _db.MenuItems.FindAsync(id);
        if (item == null) return NotFound();
        Name = item.Name; Description = item.Description; Price = item.Price;
        Category = item.Category; ImageUrl = item.ImageUrl;
        IsAvailable = item.IsAvailable; IsFeatured = item.IsFeatured;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!ModelState.IsValid) return Page();
        var item = await _db.MenuItems.FindAsync(id);
        if (item == null) return NotFound();
        item.Name = Name; item.Description = Description; item.Price = Price;
        item.Category = Category; item.ImageUrl = ImageUrl;
        item.IsAvailable = IsAvailable; item.IsFeatured = IsFeatured;
        await _db.SaveChangesAsync();
        TempData["Success"] = $"'{Name}' updated successfully.";
        return RedirectToPage("/Admin/MenuItems/Index");
    }
}
