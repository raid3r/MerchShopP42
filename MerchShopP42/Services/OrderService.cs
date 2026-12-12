using MerchShopP42.Models;

namespace MerchShopP42.Services;

public class OrderService(
    IOrderRepository orderRepository,
    ICurrentUserService currentUserService
    ) : IOrderService
{
    public async Task<Order?> GetOrderByIdAsync(int orderId)
    {
        var order = await orderRepository.GetOrderByIdAsync(orderId);
        if (order?.UserId != currentUserService.UserId)
        {
            throw new UnauthorizedAccessException("You are not authorized to access this order."); // 403 Forbidden
        }
        return order;
    }

    public async Task CheckoutAsync(int orderId)
    {

        var order = await orderRepository.GetOrderByIdAsync(orderId);
        
        if (order == null)
        {
            throw new KeyNotFoundException($"Order with ID {orderId} not found."); // 404 Not Found
        }

        if (order.Status == OrderStatus.Placed)
        {
            //TODO : Implement a custom exception for this scenario to return a 409 Conflict response.
            throw new InvalidOperationException("Order has already been placed."); // 409 Conflict
        }
        if (!order.Items.Any())
        {
            //TODO : Implement a custom exception for this scenario to return a 400 Bad Request response.
            throw new InvalidOperationException("Cannot checkout an empty cart."); // 400 Bad Request
        }

        order.Status = OrderStatus.Placed;
        order.PlacedAt = DateTime.UtcNow;
        await orderRepository.UpdateAsync(order);
        return; // 204 No Content


    }

    public async Task<Order> CreateOrderAsync()
    {
        var newOrder = new Order
        {
            Status = OrderStatus.Cart,
            CreatedAt = DateTime.UtcNow,
            PlacedAt = null,
            Items = new List<OrderItem>(),
            UserId = currentUserService.UserId ?? throw new InvalidOperationException("Unknown user.")
        };
        await orderRepository.AddAsync(newOrder);
        return newOrder;
    }

}

/*
   
Controller
Service
Repository
DbContext


  
  
  
 */ 