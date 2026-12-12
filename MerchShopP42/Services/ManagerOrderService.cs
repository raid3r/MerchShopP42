using MerchShopP42.Models;

namespace MerchShopP42.Services;

public class ManagerOrderService(
    IOrderRepository orderRepository
    ) : IManagerOrderService
{
    public async Task<Order?> GetOrderByIdAsync(int orderId)
    {
        var order = await orderRepository.GetOrderByIdAsync(orderId);
        return order;
    }
}
