using System.ComponentModel.DataAnnotations;
using Assessment3.Data;
using Assessment3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Assessment3.Pages.Admin.MenuItems;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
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
    public bool IsAvailable { get; set; } = true;

    [BindProperty]
    public bool IsFeatured { get; set; }

    public CreateModel(ApplicationDbContext db) => _db = db;

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var item = new MenuItem
        {
            Name = Name, Description = Description, Price = Price,
            Category = Category, ImageUrl = ImageUrl,
            IsAvailable = IsAvailable, IsFeatured = IsFeatured,
            CreatedAt = DateTime.UtcNow
        };
        _db.MenuItems.Add(item);
        await _db.SaveChangesAsync();
        TempData["Success"] = $"'{Name}' added to menu.";
        return RedirectToPage("/Admin/MenuItems/Index");
    }
}
