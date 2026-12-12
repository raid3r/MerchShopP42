using MerchShopP42.Models;

namespace MerchShopP42.Services;

public interface IManagerOrderService
{
    public Task<Order?> GetOrderByIdAsync(int orderId);
}
