namespace MerchShopP42.Models.DTO;

public class OrderItemDto
{
    public int ProductId { get; set; }
    public string Name { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice => Quantity * UnitPrice;
}
