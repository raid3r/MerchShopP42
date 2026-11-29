using MerchShopP42.Models;

namespace MerchShopP42.Services;

public class OrderRepository(MerchShopDb dbContext) : IOrderRepository
{
    public async Task<Order?> GetOrderByIdAsync(int orderId)
    {
        return await dbContext.Orders.FindAsync(orderId);
    }

    public async Task UpdateAsync(Order order)
    {
        dbContext.Orders.Update(order);
        await dbContext.SaveChangesAsync();
    }
}
