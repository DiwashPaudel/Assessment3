using System.Security.Claims;
using System.Text.Json;
using Assessment3.Data;
using Assessment3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Assessment3.Pages.Checkout;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public IndexModel(ApplicationDbContext db) => _db = db;

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync(string DeliveryAddress, string? Notes, string CartJson)
    {
        if (string.IsNullOrWhiteSpace(DeliveryAddress))
        {
            ModelState.AddModelError("DeliveryAddress", "Delivery address is required.");
            return Page();
        }

        List<CartItem>? cartItems;
        try { cartItems = JsonSerializer.Deserialize<List<CartItem>>(CartJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }); }
        catch { cartItems = null; }

        if (cartItems == null || !cartItems.Any())
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToPage("/Cart/Index");
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var order = new Order
        {
            UserId = userId,
            DeliveryAddress = DeliveryAddress,
            Notes = Notes,
            Status = OrderStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        decimal total = 0;
        foreach (var ci in cartItems)
        {
            var menuItem = await _db.MenuItems.FindAsync(ci.MenuItemId);
            if (menuItem == null || !menuItem.IsAvailable) continue;
            var oi = new OrderItem
            {
                MenuItemId = ci.MenuItemId,
                Quantity = ci.Quantity,
                UnitPrice = menuItem.Price
            };
            total += oi.UnitPrice * oi.Quantity;
            order.OrderItems.Add(oi);
        }

        order.TotalAmount = total + 3m; // delivery fee
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        TempData["ClearCart"] = "1";
        TempData["Success"] = $"Order #{order.Id} placed successfully! 🎉";
        return RedirectToPage("/Orders/Details", new { id = order.Id });
    }
}
