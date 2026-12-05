using MerchShopP42.Models;
using Microsoft.EntityFrameworkCore;

namespace MerchShopP42.Services;

public class OrderRepository(MerchShopDb dbContext) : IOrderRepository
{
    public async Task<Order?> GetOrderByIdAsync(int orderId)
    {
        return await dbContext.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId);
    }

    public async Task UpdateAsync(Order order)
    {
        dbContext.Orders.Update(order);
        await dbContext.SaveChangesAsync();
    }

    public async Task AddAsync(Order order)
    {
        await dbContext.Orders.AddAsync(order);
        await dbContext.SaveChangesAsync();
    }
}
