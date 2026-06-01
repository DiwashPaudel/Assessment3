using Assessment3.Data;
using Assessment3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Assessment3.Pages.Admin;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public int PendingOrders { get; set; }
    public int TotalMenuItems { get; set; }
    public List<Order> RecentOrders { get; set; } = new();

    public IndexModel(ApplicationDbContext db) => _db = db;

    public async Task OnGetAsync()
    {
        TotalOrders = await _db.Orders.CountAsync();
        TotalRevenue = await _db.Orders.Where(o => o.Status != OrderStatus.Cancelled).SumAsync(o => (decimal?)o.TotalAmount) ?? 0;
        PendingOrders = await _db.Orders.CountAsync(o => o.Status == OrderStatus.Pending);
        TotalMenuItems = await _db.MenuItems.CountAsync();
        RecentOrders = await _db.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
            .OrderByDescending(o => o.CreatedAt)
            .Take(5)
            .ToListAsync();
    }
}
