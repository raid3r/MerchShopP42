using MerchShopP42.Models;

namespace MerchShopP42.Services;

public interface IOrderRepository
{
    public Task<Order?> GetOrderByIdAsync(int orderId);

    public Task UpdateAsync(Order order);

    public Task AddAsync(Order order);

}
