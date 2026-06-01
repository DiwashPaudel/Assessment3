using System.Security.Claims;
using Assessment3.Data;
using Assessment3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Assessment3.Pages.Orders;

[Authorize]
public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public Order? Order { get; set; }
    public bool JustPlaced { get; set; }

    public DetailsModel(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole("Admin");

        Order = await _db.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
            .FirstOrDefaultAsync(o => o.Id == id && (o.UserId == userId || isAdmin));

        if (Order == null) return NotFound();
        // Flag to clear cart in JS — set by Checkout after a successful order
        JustPlaced = TempData.ContainsKey("ClearCart");
        TempData.Remove("ClearCart");
        return Page();
    }
}
