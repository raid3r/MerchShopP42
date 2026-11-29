namespace MerchShopP42.Models.DTO;

public class OrderDto
{
    //OrderDto: Id, Status, CreatedAt, PlacedAt, List<OrderItemDto>, TotalAmount
    public int Id { get; set; }
    public string Status { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? PlacedAt { get; set; }
    public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    public decimal TotalAmount => Items.Sum(i => i.TotalPrice);
}
