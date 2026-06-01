using Assessment3.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Assessment3.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<MenuItem> MenuItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Order>()
            .HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<OrderItem>()
            .HasOne(oi => oi.MenuItem)
            .WithMany(m => m.OrderItems)
            .HasForeignKey(oi => oi.MenuItemId)
            .OnDelete(DeleteBehavior.Restrict);

        // Seed menu items
        builder.Entity<MenuItem>().HasData(
            new MenuItem { Id = 1, Name = "Margherita Pizza", Description = "Classic tomato sauce, fresh mozzarella, and basil on a crispy base", Price = 18.99m, Category = "Pizza", ImageUrl = "https://images.unsplash.com/photo-1565299624946-b28f40a0ae38?w=400", IsAvailable = true, IsFeatured = true, CreatedAt = new DateTime(2026, 1, 1) },
            new MenuItem { Id = 2, Name = "BBQ Chicken Pizza", Description = "Smoky BBQ sauce, grilled chicken, red onion, and cheddar", Price = 22.99m, Category = "Pizza", ImageUrl = "https://images.unsplash.com/photo-1513104890138-7c749659a591?w=400", IsAvailable = true, IsFeatured = true, CreatedAt = new DateTime(2026, 1, 1) },
            new MenuItem { Id = 3, Name = "Pepperoni Pizza", Description = "Classic pepperoni with tomato sauce and melted mozzarella", Price = 20.99m, Category = "Pizza", ImageUrl = "https://images.unsplash.com/photo-1628840042765-356cda07504e?w=400", IsAvailable = true, IsFeatured = false, CreatedAt = new DateTime(2026, 1, 1) },
            new MenuItem { Id = 4, Name = "Classic Beef Burger", Description = "Juicy beef patty with lettuce, tomato, pickles, and special sauce", Price = 15.99m, Category = "Burgers", ImageUrl = "https://images.unsplash.com/photo-1568901346375-23c9450c58cd?w=400", IsAvailable = true, IsFeatured = true, CreatedAt = new DateTime(2026, 1, 1) },
            new MenuItem { Id = 5, Name = "Chicken Burger", Description = "Crispy fried chicken with coleslaw and honey mustard", Price = 14.99m, Category = "Burgers", ImageUrl = "https://images.unsplash.com/photo-1606755962773-d324e0a13086?w=400", IsAvailable = true, IsFeatured = false, CreatedAt = new DateTime(2026, 1, 1) },
            new MenuItem { Id = 6, Name = "Veggie Burger", Description = "Plant-based patty with avocado, tomato, and chipotle mayo", Price = 13.99m, Category = "Burgers", ImageUrl = "https://images.unsplash.com/photo-1550317138-10000687a72b?w=400", IsAvailable = true, IsFeatured = false, CreatedAt = new DateTime(2026, 1, 1) },
            new MenuItem { Id = 7, Name = "Caesar Salad", Description = "Crisp romaine, parmesan, croutons, and Caesar dressing", Price = 12.99m, Category = "Salads", ImageUrl = "https://images.unsplash.com/photo-1546793665-c74683f339c1?w=400", IsAvailable = true, IsFeatured = false, CreatedAt = new DateTime(2026, 1, 1) },
            new MenuItem { Id = 8, Name = "Greek Salad", Description = "Fresh cucumbers, tomatoes, olives, feta, and oregano", Price = 11.99m, Category = "Salads", ImageUrl = "https://images.unsplash.com/photo-1540189549336-e6e99c3679fe?w=400", IsAvailable = true, IsFeatured = false, CreatedAt = new DateTime(2026, 1, 1) },
            new MenuItem { Id = 9, Name = "Garlic Bread", Description = "Toasted sourdough with garlic butter and fresh herbs", Price = 6.99m, Category = "Sides", ImageUrl = "https://images.unsplash.com/photo-1573140247632-f8fd74997d5c?w=400", IsAvailable = true, IsFeatured = false, CreatedAt = new DateTime(2026, 1, 1) },
            new MenuItem { Id = 10, Name = "Crispy Fries", Description = "Golden crispy fries seasoned with sea salt and paprika", Price = 5.99m, Category = "Sides", ImageUrl = "https://images.unsplash.com/photo-1541592106381-b31e9677c0e5?w=400", IsAvailable = true, IsFeatured = false, CreatedAt = new DateTime(2026, 1, 1) },
            new MenuItem { Id = 11, Name = "Chocolate Lava Cake", Description = "Warm chocolate cake with a molten centre, served with vanilla ice cream", Price = 9.99m, Category = "Desserts", ImageUrl = "https://images.unsplash.com/photo-1606313564200-e75d5e30476c?w=400", IsAvailable = true, IsFeatured = true, CreatedAt = new DateTime(2026, 1, 1) },
            new MenuItem { Id = 12, Name = "Tiramisu", Description = "Classic Italian dessert with espresso-soaked ladyfingers and mascarpone", Price = 8.99m, Category = "Desserts", ImageUrl = "https://images.unsplash.com/photo-1571877227200-a0d98ea607e9?w=400", IsAvailable = true, IsFeatured = false, CreatedAt = new DateTime(2026, 1, 1) },
            new MenuItem { Id = 13, Name = "Fresh Lemonade", Description = "Freshly squeezed lemons with mint and sparkling water", Price = 4.99m, Category = "Drinks", ImageUrl = "https://images.unsplash.com/photo-1621263764928-df1444c5e859?w=400", IsAvailable = true, IsFeatured = false, CreatedAt = new DateTime(2026, 1, 1) },
            new MenuItem { Id = 14, Name = "Iced Coffee", Description = "Cold brew coffee with oat milk and caramel drizzle", Price = 5.99m, Category = "Drinks", ImageUrl = "https://images.unsplash.com/photo-1461023058943-07fcbe16d735?w=400", IsAvailable = true, IsFeatured = false, CreatedAt = new DateTime(2026, 1, 1) }
        );
    }
}
