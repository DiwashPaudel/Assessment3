using Assessment3.Data;
using Assessment3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Assessment3.Pages.Admin.Orders;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public List<Order> Orders { get; set; } = new();
    public string StatusFilter { get; set; } = string.Empty;

    public IndexModel(ApplicationDbContext db) => _db = db;

    public async Task OnGetAsync(string? status)
    {
        StatusFilter = status ?? string.Empty;
        var query = _db.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<OrderStatus>(status, out var s))
            query = query.Where(o => o.Status == s);

        Orders = await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
    }

    public async Task<IActionResult> OnPostUpdateStatusAsync(int orderId, OrderStatus status)
    {
        var order = await _db.Orders.FindAsync(orderId);
        if (order != null)
        {
            order.Status = status;
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Order #{orderId} status updated to {status}.";
        }
        return RedirectToPage();
    }
}
