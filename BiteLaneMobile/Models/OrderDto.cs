namespace BiteLaneMobile.Models;

public class OrderDto
{
    public int Id { get; set; }
    public string Status { get; set; } = "";
    public decimal TotalAmount { get; set; }
    public string? DeliveryAddress { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? Customer { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();

    public string StatusBadgeColor => Status switch
    {
        "Pending"   => "#F59E0B",
        "Confirmed" => "#3B82F6",
        "Preparing" => "#8B5CF6",
        "Ready"     => "#10B981",
        "Delivered" => "#6B7280",
        "Cancelled" => "#EF4444",
        _           => "#6B7280"
    };

    public string FormattedDate =>
        CreatedAt.ToLocalTime().ToString("dd MMM yyyy, h:mm tt");

    public string TotalFormatted => $"${TotalAmount:0.00}";
}

public class OrderItemDto
{
    public int MenuItemId { get; set; }
    public string? Name { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal => UnitPrice * Quantity;
    public string SubtotalFormatted => $"${Subtotal:0.00}";
    public string UnitPriceFormatted => $"${UnitPrice:0.00}";
}

public class MenuItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string Category { get; set; } = "";
    public string? ImageUrl { get; set; }
    public bool IsAvailable { get; set; }
    public bool IsFeatured { get; set; }
    public string PriceFormatted => $"${Price:0.00}";
}
