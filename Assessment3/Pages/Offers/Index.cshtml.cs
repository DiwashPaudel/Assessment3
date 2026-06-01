using Assessment3.Data;
using Assessment3.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Assessment3.Pages.Offers;

public class PromoCode
{
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Emoji { get; set; } = "";
    public string ValidUntil { get; set; } = "";
    public string Gradient { get; set; } = "";
    public string Border { get; set; } = "";
    public string TextColor { get; set; } = "";
    public string SubColor { get; set; } = "";
    public string BadgeColor { get; set; } = "";
}

public class WeeklyDeal
{
    public MenuItem MenuItem { get; set; } = null!;
    public int DiscountPct { get; set; }
    public decimal DealPrice => MenuItem.Price * (1 - DiscountPct / 100m);
}

public class ComboMeal
{
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public List<string> Includes { get; set; } = new();
    public decimal OriginalPrice { get; set; }
    public decimal ComboPrice { get; set; }
    public decimal Savings => OriginalPrice - ComboPrice;
}

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public List<PromoCode> PromoCodes { get; set; } = new();
    public List<WeeklyDeal> WeeklyDeals { get; set; } = new();
    public List<ComboMeal> Combos { get; set; } = new();

    public IndexModel(ApplicationDbContext db) => _db = db;

    public async Task OnGetAsync()
    {
        PromoCodes = new List<PromoCode>
        {
            new() {
                Code = "BITE20", Title = "20% Off First Order", Emoji = "🎉",
                Description = "New customers only. Min. order $20.", ValidUntil = "Expires 30 Jun",
                Gradient = "from-orange-100 to-orange-50", Border = "border-orange-300",
                TextColor = "text-orange-700", SubColor = "text-orange-500", BadgeColor = "text-orange-600"
            },
            new() {
                Code = "FREEDELIVERY", Title = "Free Delivery", Emoji = "🚀",
                Description = "On all orders over $30. All week.", ValidUntil = "This Week",
                Gradient = "from-green-100 to-emerald-50", Border = "border-green-300",
                TextColor = "text-green-700", SubColor = "text-green-600", BadgeColor = "text-green-700"
            },
            new() {
                Code = "BITELANE15", Title = "15% Off Combos", Emoji = "🤝",
                Description = "On any combo meal. Loyalty members only.", ValidUntil = "Ongoing",
                Gradient = "from-purple-100 to-indigo-50", Border = "border-purple-300",
                TextColor = "text-purple-700", SubColor = "text-purple-500", BadgeColor = "text-purple-600"
            }
        };

        var allItems = await _db.MenuItems.Where(m => m.IsAvailable).ToListAsync();

        // Pick random available items for deals with different discount %
        var dealItems = allItems.OrderBy(_ => Guid.NewGuid()).Take(6).ToList();
        var discounts = new[] { 25, 20, 15, 30, 20, 25 };
        WeeklyDeals = dealItems.Select((item, i) => new WeeklyDeal
        {
            MenuItem = item,
            DiscountPct = discounts[i % discounts.Length]
        }).ToList();

        // Static combos (realistic)
        Combos = new List<ComboMeal>
        {
            new() {
                Name = "Family Pizza Night",
                Description = "2 Large Pizzas + 2 Sides + 2 Drinks — perfect for a group",
                Includes = new() { "2× Any Pizza", "2× Crispy Fries", "2× Fresh Lemonade" },
                OriginalPrice = 66.94m, ComboPrice = 49.99m
            },
            new() {
                Name = "Burger & Fries Duo",
                Description = "Two burgers, two fries, two drinks — date night sorted",
                Includes = new() { "2× Any Burger", "2× Garlic Bread", "2× Iced Coffee" },
                OriginalPrice = 49.94m, ComboPrice = 37.99m
            },
            new() {
                Name = "Solo Lunch Deal",
                Description = "1 main, 1 side, 1 drink — the perfect lunch combo",
                Includes = new() { "1× Any Main", "1× Crispy Fries", "1× Drink of Choice" },
                OriginalPrice = 28.97m, ComboPrice = 21.99m
            },
            new() {
                Name = "Sweet Treat Bundle",
                Description = "Share desserts with someone special",
                Includes = new() { "Chocolate Lava Cake", "Tiramisu", "2× Iced Coffee" },
                OriginalPrice = 30.96m, ComboPrice = 22.99m
            }
        };
    }
}
