namespace MerchShopP42.Models;

// OrderStatus::Cart / OrderStatus::Placed
/// <summary>
/// Order status
/// </summary>
public static class OrderStatus
{
    public const string Cart = "Cart";
    public const string Placed = "Placed";
}


public class Order
{
    public int Id { get; set; }
    public string Status { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? PlacedAt { get; set; }
    public List<OrderItem> Items { get; set; } = new List<OrderItem>();
}
