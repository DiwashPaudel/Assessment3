using System.Security.Claims;
using Assessment3.Data;
using Assessment3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Assessment3.Pages.Orders;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public List<Order> Orders { get; set; } = new();

    public IndexModel(ApplicationDbContext db) => _db = db;

    public async Task OnGetAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        Orders = await _db.Orders
            .Include(o => o.OrderItems)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }
}
