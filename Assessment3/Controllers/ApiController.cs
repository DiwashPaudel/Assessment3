using Assessment3.Data;
using Assessment3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assessment3.Controllers;

[ApiController]
[Route("api")]
public class ApiController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly SignInManager<ApplicationUser> _signIn;

    public ApiController(ApplicationDbContext db, SignInManager<ApplicationUser> signIn)
    {
        _db = db;
        _signIn = signIn;
    }

    // POST /api/auth/login — JSON login for MAUI app (no antiforgery needed)
    [HttpPost("auth/login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        if (string.IsNullOrEmpty(req.Email) || string.IsNullOrEmpty(req.Password))
            return BadRequest(new { success = false, message = "Email and password required." });

        var result = await _signIn.PasswordSignInAsync(req.Email, req.Password, isPersistent: false, lockoutOnFailure: false);

        if (result.Succeeded)
        {
            // Check if user is admin
            var user = await _signIn.UserManager.FindByEmailAsync(req.Email);
            var isAdmin = user != null && await _signIn.UserManager.IsInRoleAsync(user, "Admin");
            return Ok(new { success = true, isAdmin, email = req.Email, name = user?.FullName });
        }

        return Unauthorized(new { success = false, message = "Invalid email or password." });
    }

    public record LoginRequest(string Email, string Password);

    // GET /api/menu — public endpoint for mobile app
    [HttpGet("menu")]
    public async Task<IActionResult> GetMenu([FromQuery] string? category)
    {
        var query = _db.MenuItems.Where(m => m.IsAvailable).AsQueryable();
        if (!string.IsNullOrEmpty(category))
            query = query.Where(m => m.Category == category);

        var items = await query.Select(m => new {
            m.Id, m.Name, m.Description, m.Price,
            m.Category, m.ImageUrl, m.IsAvailable, m.IsFeatured
        }).ToListAsync();
        return Ok(items);
    }

    // GET /api/menu/categories
    [HttpGet("menu/categories")]
    public async Task<IActionResult> GetCategories()
    {
        var cats = await _db.MenuItems.Select(m => m.Category).Distinct().OrderBy(c => c).ToListAsync();
        return Ok(cats);
    }

    // GET /api/orders — admin only mobile backend
    [HttpGet("orders")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetOrders([FromQuery] string? status)
    {
        var query = _db.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems).ThenInclude(oi => oi.MenuItem)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<OrderStatus>(status, out var s))
            query = query.Where(o => o.Status == s);

        var raw = await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
        var orders = raw.Select(o => new {
            o.Id,
            Status = o.Status.ToString(),   // string not int — MAUI DTO needs string
            o.TotalAmount,
            o.DeliveryAddress,
            o.Notes,
            o.CreatedAt,
            Customer = o.User?.FullName ?? o.User?.Email,
            Items = o.OrderItems.Select(oi => new {
                oi.MenuItemId,
                Name = oi.MenuItem?.Name,
                oi.Quantity,
                oi.UnitPrice
            })
        });
        return Ok(orders);
    }

    // PUT /api/orders/{id}/status — update order status from mobile
    [HttpPut("orders/{id}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusRequest req)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order == null) return NotFound();
        order.Status = req.Status;
        await _db.SaveChangesAsync();
        return Ok(new { message = $"Order {id} updated to {req.Status}" });
    }

    public record UpdateStatusRequest(OrderStatus Status);
}
