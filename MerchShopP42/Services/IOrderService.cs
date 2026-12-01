using MerchShopP42.Models;

namespace MerchShopP42.Services;

public interface IOrderService
{
    public Task<Order?> GetOrderByIdAsync(int orderId);

    public Task CheckoutAsync(int orderId);
}
